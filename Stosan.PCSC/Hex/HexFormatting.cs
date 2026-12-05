using System;
using System.Text;

namespace Stosan.Smartcard.Hex
{
    /// <summary>Hex text for the trace.</summary>
    internal static class HexFormatting
    {
        /// <summary>The bytes as hex, e.g. "3B 98 13 " with <paramref name="spaces" /> (a space after each byte).</summary>
        public static string ToHexString(this byte[] value, bool spaces)
        {
            var stringBuilder = new StringBuilder();
            foreach (var b in value)
            {
                stringBuilder.Append(b.ToString("X02"));
                if (spaces) stringBuilder.Append(' ');
            }
            return stringBuilder.ToString();
        }

        /// <summary>Hex dump with the ASCII text next to it, <paramref name="charPerLine" /> bytes per line.</summary>
        public static string Dump(string prefixValue, byte[] value, int count, int charPerLine)
        {
            return Dump(prefixValue, value, count, charPerLine, ValueFormat.HexAscii);
        }

        public static string Dump(string prefixValue, byte[] value, int count, int charPerLine, ValueFormat format)
        {
            int num1 = charPerLine;
            var stringBuilder = new StringBuilder();
            stringBuilder.Append(prefixValue);
            int length = prefixValue.Length;
            for (int index1 = 0; index1 < count; ++index1)
            {
                switch (format)
                {
                    case ValueFormat.HexAscii:
                    case ValueFormat.Hex:
                        stringBuilder.Append(ToHexString(value[index1]) + " ");
                        break;
                    case ValueFormat.AsciiHex:
                    case ValueFormat.Ascii:
                        stringBuilder.Append(ByteToAscii(value[index1]));
                        break;
                }
                if ((index1 + 1)%num1 != 0 && index1 != count - 1)
                    continue;
                stringBuilder.Append(" ");
                int num2 = (index1 + 1)%num1;
                if (num2 != 0)
                {
                    for (int index2 = 0; index2 < num1 - num2; ++index2)
                        stringBuilder.Append("   ");
                }
                if (format == ValueFormat.HexAscii || format == ValueFormat.AsciiHex)
                {
                    int num3 = (index1 + 1)%num1 != 0 ? (index1 + 1)%num1 - 1 : num1 - 1;
                    for (int index2 = index1 - num3; index2 < index1 + 1; ++index2)
                    {
                        switch (format)
                        {
                            case ValueFormat.AsciiHex:
                                stringBuilder.Append(ToHexString(value[index2]) + " ");
                                break;
                            case ValueFormat.HexAscii:
                                stringBuilder.Append(ByteToAscii(value[index2]));
                                break;
                        }
                    }
                }
                if (index1 == count - 1)
                    break;
                stringBuilder.Append(Environment.NewLine);
                for (int index2 = 0; index2 < length; ++index2)
                    stringBuilder.Append(" ");
            }
            return stringBuilder.ToString();
        }

        private static string ToHexString(byte value)
        {
            return value.ToString("X02");
        }

        private static string ByteToAscii(byte value)
        {
            if (value > 32 && value < 128)
                return ((char) value).ToString();
            return value > 13 ? ((char) value).ToString() : ".";
        }
    }
}
