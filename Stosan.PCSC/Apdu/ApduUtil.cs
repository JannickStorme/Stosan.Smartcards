using System;

namespace Stosan.Smartcard.Apdu
{
    internal class ApduUtil
    {
        public static bool DataAreEqual(byte[] a, byte[] b)
        {
            if (a == b)
                return true;
            if (a == null || b == null)
                return false;
            int num = Math.Min(a.Length, b.Length);
            for (int index = 0; index < num; ++index)
            {
                if (a[index] != b[index])
                    return false;
            }
            return true;
        }
    }
}