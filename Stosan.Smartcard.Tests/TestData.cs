using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Stosan.Smartcard.Tests
{
    /// <summary>Builds made-up card files. No real card data is used in the tests.</summary>
    internal static class TestData
    {
        /// <summary>Simplified TLV as on the card: tag (1 byte), length (1 byte), value.</summary>
        public static byte[] Tlv(params (byte Tag, byte[] Value)[] fields)
        {
            var result = new List<byte>();
            foreach (var (tag, value) in fields)
            {
                result.Add(tag);
                result.Add((byte) value.Length);
                result.AddRange(value);
            }
            return result.ToArray();
        }

        public static byte[] Ascii(string text) => Encoding.ASCII.GetBytes(text);

        public static byte[] Utf8(string text) => Encoding.UTF8.GetBytes(text);

        /// <summary>An identity file of a made-up person.</summary>
        public static byte[] IdentityFile(string birthDate = "24 MEI 1990", string validFrom = "01.02.2020",
            string validUntil = "01.02.2030", byte[] photoHash = null)
        {
            return Tlv(
                (0x01, Ascii("592000000012")),
                (0x02, new byte[] {0x53, 0x4C, 0x49, 0x4E}),
                (0x03, Ascii(validFrom)),
                (0x04, Ascii(validUntil)),
                (0x05, Utf8("Testgemeente")),
                (0x06, Ascii("90052400000")),
                (0x07, Utf8("Voorbeeld")),
                (0x08, Utf8("Jan Piet")),
                (0x09, Utf8("K")),
                (0x0A, Ascii("Belg")),
                (0x0B, Utf8("Testplaats")),
                (0x0C, Utf8(birthDate)),
                (0x0D, Ascii("M")),
                (0x0E, Utf8("")),
                (0x0F, Ascii("1")),
                (0x10, Ascii("0")),
                (0x11, photoHash ?? new byte[32]));
        }

        public static byte[] Pad(byte[] data, int zeros) => data.Concat(new byte[zeros]).ToArray();

        /// <summary>IEEE P1363 (r | s) to ASN.1 DER (SEQUENCE of two INTEGERs), as the card stores ECDSA signatures.</summary>
        public static byte[] P1363ToDer(byte[] signature)
        {
            var half = signature.Length / 2;
            byte[] Integer(byte[] value)
            {
                var start = 0;
                while (start < value.Length - 1 && value[start] == 0) start++;
                var bytes = value.Skip(start).ToList();
                if ((bytes[0] & 0x80) != 0) bytes.Insert(0, 0); // keep it positive
                return new byte[] {0x02}.Concat(Length(bytes.Count)).Concat(bytes).ToArray();
            }
            var body = Integer(signature.Take(half).ToArray()).Concat(Integer(signature.Skip(half).ToArray())).ToArray();
            return new byte[] {0x30}.Concat(Length(body.Length)).Concat(body).ToArray();
        }

        private static byte[] Length(int length) =>
            length < 0x80 ? new[] {(byte) length} : new byte[] {0x81, (byte) length};

        public static string Hex(byte[] data) => BitConverter.ToString(data).Replace("-", "");
    }
}
