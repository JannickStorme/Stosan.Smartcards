using System;
using System.Text;

namespace Stosan.Smartcard.Hex
{
    internal static class HexFormatting
    {
        public static string ByteToAscii(this byte value)
        {
            var stringBuilder = new StringBuilder();
            var bytes = new[]
            {
                value
            };
            if (value > 32 && value < 128)
                stringBuilder.Append(Encoding.ASCII.GetString(bytes, 0, 1));
            else if (value > 13)
                stringBuilder.Append((char) value);
            else
                stringBuilder.Append(".");
            return stringBuilder.ToString();
        }

        public static string ToHexString(string input)
        {
            var stringBuilder = new StringBuilder(string.Empty);
            if (!string.IsNullOrEmpty(input))
            {
                for (int startIndex = 0; startIndex < input.Length; ++startIndex)
                    stringBuilder.AppendFormat("{0:X}", Encoding.ASCII.GetBytes(input.Substring(startIndex, 1))[0]);
            }
            return stringBuilder.ToString();
        }

        public static string ToHexString(this byte value)
        {
            return value.ToString("X02");
        }

        public static string ToHexString(this char value)
        {
            return Convert.ToByte(value).ToString("X02");
        }

        public static string ToHexString(this ushort value)
        {
            return value.ToString("X02");
        }

        public static string ToHexString(this ushort value, bool spaces)
        {
            return spaces
                ? ToHexString(value.UshortToByteArray(), true)
                : ToHexString(value.UshortToByteArray());
        }

        public static string ToHexString(this ushort value, bool spaces, bool reverseByteOrder)
        {
            if (spaces)
                return value.UshortToByteArray(reverseByteOrder).ToHexString(true);
            return value.UshortToByteArray(reverseByteOrder).ToHexString();
        }

        public static string ToHexString(this uint value)
        {
            return value.ToString("X02");
        }

        public static string ToHexString(this uint value, bool spaces)
        {
            if (spaces)
                return value.UintToByteArray().ToHexString(true);
            return value.UintToByteArray().ToHexString();
        }

        public static string ToHexString(this uint value, bool spaces, bool reverseByteOrder)
        {
            if (spaces)
                return value.UintToByteArray(reverseByteOrder).ToHexString(true);
            return value.UintToByteArray(reverseByteOrder).ToHexString();
        }

        public static string ToHexString(this byte[] value)
        {
            return ToHexString(value, false);
        }

        public static string ToHexString(this byte[] value, bool spaces)
        {
            return ToHexString(value, value.Length, spaces);
        }

        public static string ToHexString(this byte[] value, int count, bool spaces)
        {
            var stringBuilder = new StringBuilder();
            for (int index = 0; index < count; ++index)
            {
                if (spaces)
                    stringBuilder.Append(value[index].ToString("X02") + " ");
                else
                    stringBuilder.Append(value[index].ToString("X02"));
            }
            return stringBuilder.ToString();
        }

        public static string DumpAscii(this byte[] value)
        {
            return Dump("", value, value.Length, 16, ValueFormat.Ascii);
        }

        public static string DumpAscii(this byte[] value, int count)
        {
            return Dump("", value, count, 16, ValueFormat.Ascii);
        }

        public static string DumpAscii(this byte[] value, int count, int charPerLine)
        {
            return Dump("", value, count, charPerLine, ValueFormat.Ascii);
        }

        public static string DumpAscii(string prefixValue, byte[] value, int count, int charPerLine)
        {
            return Dump("", value, count, charPerLine, ValueFormat.Ascii);
        }

        public static string DumpHex(this byte[] value)
        {
            return Dump("", value, value.Length, 16, ValueFormat.Hex);
        }

        public static string DumpHex(this byte[] value, int count)
        {
            return Dump("", value, count, 16, ValueFormat.Hex);
        }

        public static string DumpHex(this byte[] value, int count, int charPerLine)
        {
            return Dump("", value, count, charPerLine, ValueFormat.Hex);
        }

        public static string DumpHex(string prefixValue, byte[] value, int count, int charPerLine)
        {
            return Dump(prefixValue, value, count, charPerLine, ValueFormat.Hex);
        }

        public static string Dump(this byte[] value)
        {
            return Dump("", value, value.Length, 16, ValueFormat.HexAscii);
        }

        public static string Dump(string prefixValue, byte[] value)
        {
            return Dump(prefixValue, value, value.Length, 16, ValueFormat.HexAscii);
        }

        public static string Dump(byte[] value, int count)
        {
            return Dump("", value, count, 16, ValueFormat.HexAscii);
        }

        public static string Dump(string prefixValue, byte[] value, int count)
        {
            return Dump(prefixValue, value, count, 16, ValueFormat.HexAscii);
        }

        public static string Dump(byte[] value, int count, int charPerLine)
        {
            return Dump("", value, count, charPerLine, ValueFormat.HexAscii);
        }

        public static string Dump(string prefixValue, byte[] value, int count, int charPerLine)
        {
            return Dump(prefixValue, value, count, charPerLine, ValueFormat.HexAscii);
        }

        public static string Dump(byte[] value, int count, int charPerLine, ValueFormat format)
        {
            return Dump("", value, count, charPerLine, format);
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
                if (format != ValueFormat.Hex || format != ValueFormat.Ascii)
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
    }
}