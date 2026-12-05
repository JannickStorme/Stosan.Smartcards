using System;
using System.IO;
using System.Text;

namespace Stosan.Smartcard.EID
{
    public class Address
    {
        private Address()
        {
            Street = string.Empty;
            Zip = string.Empty;
            Municipality = string.Empty;
        }

        public string Street { get; private set; }

        public string Zip { get; private set; }

        public string Municipality { get; private set; }

        internal static Address Parse(byte[] data)
        {
            var address = new Address();
            using (var memoryStream = new MemoryStream(data))
            {
                using (var binaryReader = new BinaryReader(memoryStream))
                {
                    byte b = binaryReader.ReadByte();
                    while (b != 0x00 && binaryReader.BaseStream.Position < data.Length)
                    {
                        byte length = binaryReader.ReadByte();
                        byte[] bytes = binaryReader.ReadBytes(length);
                        switch (b)
                        {
                            case 0x01:
                                address.Street = Encoding.UTF8.GetString(bytes);
                                break;
                            case 0x02:
                                address.Zip = Encoding.UTF8.GetString(bytes);
                                break;
                            case 0x03:
                                address.Municipality = Encoding.UTF8.GetString(bytes);
                                break;
                        }
                        if (binaryReader.BaseStream.Position >= data.Length)
                            break;
                        b = binaryReader.ReadByte();
                    }
                }
            }
            return address;
        }

        public override string ToString()
        {
            return $"{Street} - {Zip} {Municipality}";
        }
    }
}