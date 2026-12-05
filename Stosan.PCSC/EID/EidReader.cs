using Stosan.Smartcard.Apdu;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Stosan.Smartcard.EID
{
    public class EidReader
    {
        // The only ATR this reader accepts (an older Belgian eID applet). Other cards return null.
        private const string SupportedAtr = "3B 98 13 40 0A A5 03 01 01 01 AD 13 11 ";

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
                reader.Connect(_ReaderName);
                reader.ActivateCard(ScardShareMode.Shared, ScardProtocol.Tx);
                if (!reader.WinSCard.IsCardPresent)
                {
                    SmartcardTrace.Write("EID: no card in the reader");
                    return null;
                }

                var atr = reader.WinSCard.AtrString;
                if (!atr.Equals(SupportedAtr))
                {
                    SmartcardTrace.Write($"EID: ATR not supported: [{atr.Trim()}], expected [{SupportedAtr.Trim()}]");
                    return null;
                }

                var selectIdentityCmd = new CmdApdu(new byte[]
                    {0x00, 0xA4, 0x08, 0x0C, 0x06, 0x3F, 0x00, 0xDF, 0x01, 0x40, 0x31});

                var extractIdentity = ReadFile(reader, selectIdentityCmd, "identity (DF01/4031)");
                if (extractIdentity == null) return null;
                result = Identity.Parse(extractIdentity);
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
