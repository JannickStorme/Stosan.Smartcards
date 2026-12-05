using System;
using System.Globalization;

namespace Stosan.Smartcard.Hex
{
    internal static class HexUtil
    {
        public static bool IsHexChar(char value)
        {
            value = char.ToUpper(value);
            return value >= 48 && value <= 57 || value >= 65 && value <= 70;
        }

        public static byte HexToByte(string value, int startindex)
        {
            int length = 0;
            if (string.IsNullOrEmpty(value))
                throw new ArgumentNullException("hexString");
            if (value.Length > 1 && startindex + 2 > value.Length)
                throw new ArgumentOutOfRangeException(nameof(startindex),
                    "startindex and hexString.Length must refer to a location within the hexString.");
            if (value.Length == 1)
                length = 1;
            else if (value.Length >= 2)
                length = 2;
            return byte.Parse(value.Substring(startindex, length), NumberStyles.HexNumber);
        }

        public static byte[] UshortToByteArray(this ushort value)
        {
            return UshortToByteArray(value, false);
        }

        public static byte[] UshortToByteArray(this ushort value, bool reverseByteOrder)
        {
            return UintToByteArray(value, reverseByteOrder);
        }

        public static byte[] UintToByteArray(this uint value)
        {
            return UintToByteArray(value, false);
        }

        public static byte[] UintToByteArray(this uint value, bool reverseByteOrder)
        {
            var numArray1 = new byte[4];
            int length = 0;
            do
            {
                numArray1[length++] = (byte) (value%256U);
            } while ((value /= 256U) > 0U);
            var numArray2 = new byte[length];
            if (reverseByteOrder)
            {
                for (int index = 0; index < numArray2.Length; ++index)
                    numArray2[index] = numArray1[index];
            }
            else
            {
                int num = 0;
                while (--length >= 0)
                    numArray2[num++] = numArray1[length];
            }
            return numArray2;
        }
    }
}