using Stosan.Smartcard.Apdu;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Stosan.Smartcard.EID
{
    public class EidReader
    {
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
            var reader = new SmartcardReader();
            Identity result = null;
            try
            {
                reader.Connect(_ReaderName);
                reader.ActivateCard(ScardShareMode.Shared, ScardProtocol.Tx);
                if (!reader.WinSCard.IsCardPresent ||
                    !reader.WinSCard.AtrString.Equals("3B 98 13 40 0A A5 03 01 01 01 AD 13 11 "))
                    return null;

                var selectIdentityCmd = new CmdApdu(new byte[]
                    {0x00, 0xA4, 0x08, 0x0C, 0x06, 0x3F, 0x00, 0xDF, 0x01, 0x40, 0x31});

                var extractIdentity = ReadFile(reader, selectIdentityCmd);
                if (extractIdentity == null) return null;
                result = Identity.Parse(extractIdentity);

                var selectAddressCmd = new CmdApdu(new byte[]
                    {0x00, 0xA4, 0x08, 0x0C, 0x06, 0x3F, 0x00, 0xDF, 0x01, 0x40, 0x33});
                var extractAddress = ReadFile(reader, selectAddressCmd);
                if (extractAddress != null) result.Addres = Address.Parse(extractAddress);

                if (includePhoto)
                {
                    var selectPhotoApdu = new CmdApdu(new byte[]
                        {0x00, 0xA4, 0x08, 0x0C, 0x06, 0x3F, 0x00, 0xDF, 0x01, 0x40, 0x35});
                    result.Photo = ReadFile(reader, selectPhotoApdu);
                }
            }
            finally
            {
                reader.Disconnect();
            }

            return result;
        }

        private static byte[] ReadFile(SmartcardReader reader, CmdApdu selectCmd)
        {
            var respApdu = reader.Exchange(selectCmd); // Select file
            if (respApdu.SW1SW2 != 0x9000)
                return null;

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
                            return null;
                        break;
                }

                // Last frame command
                command = new List<byte> { 0x00, 0xB0 };
                command.AddRange(BitConverter.GetBytes(position).Reverse());
                command.Add(respApdu.SW2.Value);
                respApdu = reader.Exchange(new CmdApdu(command.ToArray()));
                if (respApdu.SW1SW2 == 0x9000)
                {
                    bytes.AddRange(respApdu.Data);
                    return bytes.ToArray();
                }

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
            finally
            {
                pcscReader.ReleaseContext();
            }

            return results;
        }

        
    }
}