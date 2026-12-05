using Stosan.Smartcard.Apdu;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Stosan.Smartcard.EID
{
    public class EidReader
    {
        // ATRs of Belgian eID cards in "Belgian Electronic Identity Card content" v5.4. Only used for the trace:
        // a card is accepted when GET CARD DATA works, as that document advises (the applet version is in the answer).
        private static readonly string[] KnownAtrs =
        {
            "3B 98 94 40 0A A5 03 01 01 01 AD 13 10",
            "3B 98 13 40 0A A5 03 01 01 01 AD 13 11",
            "3B 7F 96 00 00 80 31 80 65 B0 85"
        };

        private readonly string _ReaderName;

        public EidReader(string readerName)
        {
            _ReaderName = readerName;
        }

        public Identity ReadIdentity()
        {
            return ReadIdentity(true);
        }

        public Identity ReadIdentity(bool includePhoto)
        {
            return ReadIdentityCore(includePhoto, CancellationToken.None);
        }

        /// <summary>
        ///     <see cref="ReadIdentity(bool)" /> on a background thread. Cancelling stops between two files; a command that
        ///     is on its way to the card is finished first.
        /// </summary>
        public Task<Identity> ReadIdentityAsync(bool includePhoto = true, CancellationToken cancellationToken = default)
        {
            return Task.Run(() => ReadIdentityCore(includePhoto, cancellationToken), cancellationToken);
        }

        /// <summary><see cref="ReadCardInfo" /> on a background thread.</summary>
        public Task<CardInfo> ReadCardInfoAsync(CancellationToken cancellationToken = default)
        {
            return Task.Run(() => ReadCardInfo(), cancellationToken);
        }

        /// <summary><see cref="ReadPinStatus" /> on a background thread.</summary>
        public Task<PinStatus> ReadPinStatusAsync(CancellationToken cancellationToken = default)
        {
            return Task.Run(() => ReadPinStatus(), cancellationToken);
        }

        /// <summary><see cref="ReadCertificates" /> on a background thread. Cancelling stops between two certificates.</summary>
        public Task<EidCertificates> ReadCertificatesAsync(CancellationToken cancellationToken = default)
        {
            return Task.Run(() => ReadCertificatesCore(cancellationToken), cancellationToken);
        }

        private Identity ReadIdentityCore(bool includePhoto, CancellationToken token)
        {
            SmartcardTrace.Write($"EID: ReadIdentity(reader: {_ReaderName}, includePhoto: {includePhoto})");
            var stopwatch = Stopwatch.StartNew();
            var reader = new SmartcardReader();
            Identity result = null;
            try
            {
                var cardInfo = ConnectToEid(reader);
                if (cardInfo == null) return null;

                var selectIdentityCmd = new CmdApdu(new byte[]
                    {0x00, 0xA4, 0x08, 0x0C, 0x06, 0x3F, 0x00, 0xDF, 0x01, 0x40, 0x31});

                var extractIdentity = ReadFileWithRetry(reader, selectIdentityCmd, "identity (DF01/4031)", token);
                if (extractIdentity == null) return null;
                result = Identity.Parse(extractIdentity);
                result.Card = cardInfo;
                SmartcardTrace.Write($"EID: identity parsed, empty fields: {string.Join(", ", result.EmptyFields()).OrNone()}");

                var selectAddressCmd = new CmdApdu(new byte[]
                    {0x00, 0xA4, 0x08, 0x0C, 0x06, 0x3F, 0x00, 0xDF, 0x01, 0x40, 0x33});
                var extractAddress = ReadFileWithRetry(reader, selectAddressCmd, "address (DF01/4033)", token);
                if (extractAddress != null)
                {
                    result.Address = Address.Parse(extractAddress);
                    SmartcardTrace.Write($"EID: address parsed, empty fields: {string.Join(", ", result.Address.EmptyFields()).OrNone()}");
                }

                if (includePhoto)
                {
                    var selectPhotoApdu = new CmdApdu(new byte[]
                        {0x00, 0xA4, 0x08, 0x0C, 0x06, 0x3F, 0x00, 0xDF, 0x01, 0x40, 0x35});
                    result.Photo = ReadFileWithRetry(reader, selectPhotoApdu, "photo (DF01/4035)", token);
                    result.PhotoVerified = Identity.CheckPhoto(result.Photo, result.PhotoHash);
                    SmartcardTrace.Write(result.PhotoVerified == null
                        ? "EID: photo not checked (no photo or no hash)"
                        : $"EID: photo {(result.PhotoVerified.Value ? "matches" : "DOES NOT MATCH")} the hash in the identity file " +
                          $"({(result.PhotoHash.Length == 20 ? "SHA-1" : result.PhotoHash.Length == 48 ? "SHA-384" : "SHA-256")})");
                }

                // The National Register signed the identity and address files: check that offline.
                var identitySignature = ReadFileWithRetry(reader, SelectPath(0xDF01, 0x4032), "identity signature (DF01/4032)", token);
                var addressSignature = ReadFileWithRetry(reader, SelectPath(0xDF01, 0x4034), "address signature (DF01/4034)", token);
                var certificates = new EidCertificates();
                ReadCertificate(reader, certificates, 0x503C, token);
                ReadCertificate(reader, certificates, 0x503B, token);
                result.Signature = RrnSignatureCheck.Check(extractIdentity, identitySignature, extractAddress, addressSignature, certificates);
                SmartcardTrace.Write($"EID: {result.Signature.ToTraceString()}");
            }
            catch (OperationCanceledException)
            {
                SmartcardTrace.Write($"EID: cancelled after {stopwatch.ElapsedMilliseconds} ms");
                throw;
            }
            catch (Exception ex)
            {
                SmartcardTrace.Write($"EID: failed after {stopwatch.ElapsedMilliseconds} ms: {ex}");
                throw;
            }
            finally
            {
                reader.Disconnect();
            }

            SmartcardTrace.Write($"EID: done in {stopwatch.ElapsedMilliseconds} ms");
            return result;
        }

        /// <summary>
        ///     Reads the versions and the life cycle of the card (GET CARD DATA). No PIN is needed.
        ///     Returns null when there is no card or it is no Belgian eID.
        /// </summary>
        public CardInfo ReadCardInfo()
        {
            SmartcardTrace.Write($"EID: ReadCardInfo(reader: {_ReaderName})");
            var reader = new SmartcardReader();
            try
            {
                return ConnectToEid(reader);
            }
            finally
            {
                reader.Disconnect();
            }
        }

        /// <summary>
        ///     How many tries the card holder PIN has left, asked without a PIN and without lowering the counter:
        ///     applet 1.8: GET CARD DATA with P2 = 01 (the count is appended);
        ///     applet 1.7: VERIFY with an empty PIN (Lc = 0), which the 1.7 manual says does not count as a try;
        ///     older cards: GET PIN STATUS (80 EA). VERIFY is never sent to them: on applet 1.1 an empty PIN counts as a wrong one.
        /// </summary>
        public PinStatus ReadPinStatus()
        {
            SmartcardTrace.Write($"EID: ReadPinStatus(reader: {_ReaderName})");
            var reader = new SmartcardReader();
            try
            {
                var cardInfo = ConnectToEid(reader);
                if (cardInfo == null) return null;

                PinStatus status;
                if (cardInfo.AppletVersion >= 0x18)
                {
                    var resp = Exchange(reader, new byte[] {0x80, 0xE4, 0x00, 0x01, CardInfo.Length + 3});
                    var tries = resp.SW1SW2 == 0x9000 && resp.Data.Length > CardInfo.Length ? resp.Data[CardInfo.Length] : (byte) 0xFF;
                    status = new PinStatus(tries == 0xFF ? (int?) null : tries, false, "GET CARD DATA (P2 = 01)");
                }
                else if (cardInfo.AppletVersion == 0x17)
                {
                    // 00 20 00 01 without data: PIN reference 01 = PINcardholder.
                    var resp = Exchange(reader, new byte[] {0x00, 0x20, 0x00, 0x01});
                    if (resp.SW1SW2 == 0x9000)
                        status = new PinStatus(null, true, "VERIFY with empty PIN");
                    else if (resp.SW1 == 0x63 && resp.SW2.HasValue && (resp.SW2.Value & 0xF0) == 0xC0)
                        status = new PinStatus(resp.SW2.Value & 0x0F, false, "VERIFY with empty PIN");
                    else if (resp.SW1SW2 == 0x6983)
                        status = new PinStatus(0, false, "VERIFY with empty PIN");
                    else
                        status = new PinStatus(null, false, $"VERIFY with empty PIN, SW1SW2 0x{resp.SW1SW2:X04}");
                }
                else
                {
                    var resp = Exchange(reader, new byte[] {0x80, 0xEA, 0x00, 0x01, 0x01});
                    status = resp.SW1SW2 == 0x9000 && resp.Data.Length > 0
                        ? new PinStatus(resp.Data[0], false, "GET PIN STATUS")
                        : new PinStatus(null, false, $"GET PIN STATUS, SW1SW2 0x{resp.SW1SW2:X04}");
                }

                SmartcardTrace.Write($"EID: PIN status: {status} (via {status.Method})");
                return status;
            }
            finally
            {
                reader.Disconnect();
            }
        }

        /// <summary>
        ///     Reads the five certificates in DF00 (authentication, signature, CA, root CA, RRN). No PIN is needed.
        ///     Returns null when there is no card or it is no Belgian eID.
        /// </summary>
        public EidCertificates ReadCertificates()
        {
            return ReadCertificatesCore(CancellationToken.None);
        }

        private EidCertificates ReadCertificatesCore(CancellationToken token)
        {
            SmartcardTrace.Write($"EID: ReadCertificates(reader: {_ReaderName})");
            var reader = new SmartcardReader();
            try
            {
                if (ConnectToEid(reader) == null) return null;
                var certificates = new EidCertificates();
                foreach (var (file, _) in EidCertificates.Files)
                    ReadCertificate(reader, certificates, file, token);
                return certificates;
            }
            finally
            {
                reader.Disconnect();
            }
        }

        private void ReadCertificate(SmartcardReader reader, EidCertificates certificates, ushort file, CancellationToken token)
        {
            var name = Array.Find(EidCertificates.Files, f => f.File == file).Name;
            var data = ReadFileWithRetry(reader, SelectPath(0xDF00, file), $"{name} certificate (DF00/{file:X4})", token);
            try
            {
                var certificate = EidCertificates.Parse(data);
                certificates.Set(file, certificate);
                // Only the length and key type: the subject of the two personal certificates holds the name and the
                // national number, and their validity follows the card. The validity of the CA certificates is logged.
                var personal = file == 0x5038 || file == 0x5039;
                SmartcardTrace.Write(certificate == null
                    ? $"EID: {name} certificate: file is empty"
                    : $"EID: {name} certificate: {certificate.RawData.Length} bytes, {certificate.PublicKey.Oid.FriendlyName}" +
                      (personal ? "" : $", valid {certificate.NotBefore:yyyy-MM-dd} to {certificate.NotAfter:yyyy-MM-dd}"));
            }
            catch (Exception ex)
            {
                SmartcardTrace.Write($"EID: {name} certificate could not be parsed: {ex.Message}");
            }
        }

        /// <summary>
        ///     Some readers now and then fail a transmit with an I/O error (0x45D) in the middle of a long read, sometimes
        ///     several times in a row. Then wait a little, connect again and read the whole file once more
        ///     (<see cref="ReadAttempts" /> tries, waiting 100, 200, 300... ms).
        /// </summary>
        private byte[] ReadFileWithRetry(SmartcardReader reader, CmdApdu selectCmd, string fileName, CancellationToken token)
        {
            for (var attempt = 1; ; attempt++)
            {
                token.ThrowIfCancellationRequested();
                try
                {
                    return ReadFile(reader, selectCmd, fileName);
                }
                catch (SmartcardException ex) when (attempt < ReadAttempts)
                {
                    SmartcardTrace.Write($"EID: reading {fileName} failed (0x{ex.Status:X8} {ex.Message.Trim()}), " +
                                         $"connecting again for try {attempt + 1} of {ReadAttempts}");
                    reader.Disconnect();
                    if (token.WaitHandle.WaitOne(100 * attempt)) token.ThrowIfCancellationRequested();
                    if (ConnectToEid(reader) == null) throw;
                }
            }
        }

        /// <summary>SELECT by path from the MF: 3F00 / df / ef, no answer data (P2 = 0C).</summary>
        private static CmdApdu SelectPath(ushort df, ushort ef)
        {
            return new CmdApdu(new byte[]
                {0x00, 0xA4, 0x08, 0x0C, 0x06, 0x3F, 0x00, (byte) (df >> 8), (byte) df, (byte) (ef >> 8), (byte) ef});
        }

        /// <summary>Connects, checks there is a card and asks GET CARD DATA. Null when it is no Belgian eID.</summary>
        private CardInfo ConnectToEid(SmartcardReader reader)
        {
            reader.Connect(_ReaderName);
            reader.ActivateCard(ScardShareMode.Shared, ScardProtocol.Tx);
            if (!reader.WinSCard.IsCardPresent)
            {
                SmartcardTrace.Write("EID: no card in the reader");
                return null;
            }

            // Keep other applications (Windows, a browser with eID) off the card until we disconnect.
            reader.WinSCard.BeginTransaction();

            var atr = reader.WinSCard.AtrString.Trim();
            var known = KnownAtrs.Any(a => atr.StartsWith(a, StringComparison.Ordinal));
            SmartcardTrace.Write($"EID: ATR [{atr}]{(known ? "" : " is not in the list of known eID ATRs, trying anyway")}");

            var resp = Exchange(reader, new byte[] {0x80, 0xE4, 0x00, 0x00, CardInfo.Length});
            if (resp.SW1SW2 != 0x9000 || resp.Data == null || resp.Data.Length < CardInfo.Length)
            {
                SmartcardTrace.Write($"EID: GET CARD DATA failed (SW1SW2 0x{resp.SW1SW2:X04}): not a Belgian eID card");
                return null;
            }

            var cardInfo = CardInfo.Parse(resp.Data);
            cardInfo.Atr = atr;
            SmartcardTrace.Write($"EID: card data: {cardInfo.ToTraceString()}");
            return cardInfo;
        }

        /// <summary>Sends a command; on "6C xx" (wrong length) sends it again with length xx.</summary>
        private static RespApdu Exchange(SmartcardReader reader, byte[] command)
        {
            var resp = reader.Exchange(new CmdApdu(command));
            if (resp.SW1 == 0x6C && resp.SW2.HasValue && command.Length == 5)
            {
                var retry = (byte[]) command.Clone();
                retry[4] = resp.SW2.Value;
                resp = reader.Exchange(new CmdApdu(retry));
            }
            return resp;
        }

        /// <summary>
        ///     Bytes asked per READ BINARY. Smaller blocks (240, 224, 128) were measured against a reader with I/O errors:
        ///     no difference, so the maximum is kept.
        /// </summary>
        private const int ReadBlockSize = 256;

        /// <summary>Tries per file when the reader fails a transmit (the errors can come several in a row).</summary>
        internal static int ReadAttempts = 5;

        private static byte[] ReadFile(SmartcardReader reader, CmdApdu selectCmd, string fileName)
        {
            var respApdu = reader.Exchange(selectCmd); // Select file
            if (respApdu.SW1SW2 != 0x9000)
            {
                SmartcardTrace.Write($"EID: select {fileName} failed, SW1SW2: 0x{respApdu.SW1SW2:X04}");
                return null;
            }

            ushort position = 0x00;
            var bytes = new List<byte>();
            while (true)
            {
                var command = new List<byte> { 0x00, 0xB0 };
                command.Add((byte) (position >> 8)); // offset, big-endian
                command.Add((byte) position);
                command.Add(unchecked((byte) ReadBlockSize)); // 256 is sent as 00
                respApdu = reader.Exchange(new CmdApdu(command.ToArray()));
                switch (respApdu.SW1)
                {
                    case 0x90:
                        var data = respApdu.Data ?? new byte[0];
                        bytes.AddRange(data);
                        position += (ushort) data.Length;
                        if (data.Length < ReadBlockSize)
                        {
                            // Less than asked: that was the end of the file.
                            SmartcardTrace.Write($"EID: read {fileName}: {bytes.Count} bytes");
                            return bytes.ToArray();
                        }
                        continue;
                    default:
                        // A file that is an exact multiple of the block size ends with "offset outside the file".
                        if (respApdu.SW1SW2 == 0x6B00 && bytes.Count > 0)
                        {
                            SmartcardTrace.Write($"EID: read {fileName}: {bytes.Count} bytes");
                            return bytes.ToArray();
                        }
                        if (respApdu.SW1 != 0x6C || !respApdu.SW2.HasValue)
                        {
                            SmartcardTrace.Write($"EID: read {fileName} at offset {position} failed, SW1SW2: 0x{respApdu.SW1SW2:X04}");
                            return null;
                        }
                        break;
                }

                // Last frame command: 6C xx means "read again with length xx".
                command = new List<byte> { 0x00, 0xB0 };
                command.Add((byte) (position >> 8)); // offset, big-endian
                command.Add((byte) position);
                command.Add(respApdu.SW2.Value);
                respApdu = reader.Exchange(new CmdApdu(command.ToArray()));
                if (respApdu.SW1SW2 == 0x9000)
                {
                    bytes.AddRange(respApdu.Data);
                    SmartcardTrace.Write($"EID: read {fileName}: {bytes.Count} bytes");
                    return bytes.ToArray();
                }

                SmartcardTrace.Write($"EID: last read of {fileName} at offset {position} failed, SW1SW2: 0x{respApdu.SW1SW2:X04}");
                return null;
            }
        }

        public static List<string> EnumSmartCardReaders()
        {
            var results = new List<string>();
            var pcscReader = new WinSCard();
            try
            {

                pcscReader.EstablishContext();
                pcscReader.ListReaders();
                if (pcscReader.ReaderNames != null)
                {
                    results.AddRange(pcscReader.ReaderNames);
                }
            }
            catch (Exception ex)
            {
                SmartcardTrace.Write($"EID: listing readers failed: {ex.Message}");
                throw;
            }
            finally
            {
                pcscReader.ReleaseContext();
            }

            SmartcardTrace.Write($"EID: {results.Count} reader(s) found");
            return results;
        }
    }

    internal static class TraceText
    {
        public static string OrNone(this string text)
        {
            return string.IsNullOrEmpty(text) ? "none" : text;
        }
    }
}
