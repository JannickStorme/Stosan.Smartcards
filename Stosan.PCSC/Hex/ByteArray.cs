using System.Collections.Generic;

namespace Stosan.Smartcard.Hex
{
    internal static class ByteArray
    {
        public static byte[] RotateLeft(this byte[] data)
        {
            var list = new List<byte>(data);
            byte num = list[0];
            list.RemoveAt(0);
            list.Add(num);
            return list.ToArray();
        }

        public static byte[] RotateRight(this byte[] data)
        {
            var list = new List<byte>(data);
            byte num = list[data.Length - 1];
            list.RemoveAt(data.Length - 1);
            list.Insert(0, num);
            return list.ToArray();
        }

        public static bool DataAreEqual(this byte[] a, byte[] b)
        {
            if (a == b)
                return true;
            if (a == null || b == null || a.Length != b.Length)
                return false;
            for (int index = 0; index < a.Length; ++index)
            {
                if (a[index] != b[index])
                    return false;
            }
            return true;
        }

        public static bool DataAreEqual(this byte[] a, byte[] b, int length)
        {
            return DataAreEqual(a, 0, b, 0, length);
        }

        public static bool DataAreEqual(this byte[] a, int aIndex, byte[] b, int bIndex, int length)
        {
            if (a == b)
                return true;
            if (a == null || b == null)
                return false;
            for (int index = 0; index < length; ++index)
            {
                if (a[aIndex + index] != b[bIndex + index])
                    return false;
            }
            return true;
        }
    }
}