namespace Stosan.Smartcard.Apdu
{
    internal interface ICmdApdu
    {
        byte CLA { get; set; }

        byte INS { get; set; }

        byte P1 { get; set; }

        byte P2 { get; set; }

        int? Lc { get; set; }

        byte[] Data { get; set; }

        int? Le { get; set; }

        byte[] GetBytes();

        void SetValue(string cmdApduString);

        void SetValue(byte[] cmdApduBuffer);

        bool Equals(object obj);

        string ToString();

        int GetHashCode();

        object Clone();
    }
}