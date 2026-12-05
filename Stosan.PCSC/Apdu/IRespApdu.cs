namespace Stosan.Smartcard.Apdu
{
    internal interface IRespApdu
    {
        byte[] Data { get; }

        int ReaderStatus { get; }

        int RespLength { get; }

        ushort? SW1SW2 { get; }

        byte? SW2 { get; set; }

        byte? SW1 { get; }

        bool Equals(object obj);

        int GetHashCode();

        string ToString();
    }
}