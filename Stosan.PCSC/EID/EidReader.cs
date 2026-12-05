using Stosan.Smartcard.Apdu;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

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

                var extractIdentity = ReadFile(reader, selectIdentityCmd, "identity (DF01/4031)");
                if (extractIdentity == null) return null;
                result = Identity.Parse(extractIdentity);
                result.Card = cardInfo;
                SmartcardTrace.Write($"EID: identity parsed, empty fields: {string.Join(", ", result.EmptyFields()).OrNone()}");

                var selectAddressCmd = new CmdApdu(new byte[]
                    {0x00, 0xA4, 0x08, 0x0C, 0x06, 0x3F, 0x00, 0xDF, 0x01, 0x40, 0x33});
                var extractAddress = ReadFile(reader, selectAddressCmd, "address (DF01/4033)");
                if (extractAddress != null)
                {
                    result.Addres = Address.Parse(extractAddress);
                    SmartcardTrace.Write($"EID: address parsed, empty fields: {string.Join(", ", result.Addres.EmptyFields()).OrNone()}");
                }

                if (includePhoto)
                {
                    var selectPhotoApdu = new CmdApdu(new byte[]
                        {0x00, 0xA4, 0x08, 0x0C, 0x06, 0x3F, 0x00, 0xDF, 0x01, 0x40, 0x35});
                    result.Photo = ReadFile(reader, selectPhotoApdu, "photo (DF01/4035)");
                    result.PhotoVerified = Identity.CheckPhoto(result.Photo, result.PhotoHash);
                    SmartcardTrace.Write(result.PhotoVerified == null
                        ? "EID: photo not checked (no photo or no hash)"
                        : $"EID: photo {(result.PhotoVerified.Value ? "matches" : "DOES NOT MATCH")} the hash in the identity file " +
                          $"({(result.PhotoHash.Length == 20 ? "SHA-1" : result.PhotoHash.Length == 48 ? "SHA-384" : "SHA-256")})");
                }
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
                command.AddRange(BitConverter.GetBytes(position).Reverse());
                command.Add(0x00);
                respApdu = reader.Exchange(new CmdApdu(command.ToArray()));
                switch (respApdu.SW1)
                {
                    case 0x90:
                        bytes.AddRange(respApdu.Data);
                        position += 256; // 256 max per read
                        continue;
                    default:
                        if (respApdu.SW1 != 0x6C || !respApdu.SW2.HasValue)
                        {
                            SmartcardTrace.Write($"EID: read {fileName} at offset {position} failed, SW1SW2: 0x{respApdu.SW1SW2:X04}");
                            return null;
                        }
                        break;
                }

                // Last frame command: 6C xx means "read again with length xx".
                command = new List<byte> { 0x00, 0xB0 };
                command.AddRange(BitConverter.GetBytes(position).Reverse());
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
