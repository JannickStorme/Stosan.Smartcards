using System;
using System.Text;
using Stosan.Smartcard.Hex;

namespace Stosan.Smartcard.Apdu
{
    /// <summary>A response APDU: the data, then the status word SW1 SW2.</summary>
    internal class RespApdu
    {
        private readonly byte[] _RespApdu;

        /// <param name="respApdu">The buffer the card answered in.</param>
        /// <param name="length">The number of bytes received, the status word included.</param>
        public RespApdu(byte[] respApdu, int length)
        {
            Data = new byte[0];
            if (respApdu == null || length < 2)
                return;
            _RespApdu = respApdu;
            RespLength = length;
            if (length > 2)
            {
                Data = new byte[length - 2];
                Array.Copy(respApdu, Data, length - 2);
            }
            SW1 = respApdu[length - 2];
            SW2 = respApdu[length - 1];
            SW1SW2 = (ushort) ((respApdu[length - 2] << 8) | respApdu[length - 1]);
        }

        public int RespLength { get; }

        /// <summary>The data without the status word; empty (never null) when there is none.</summary>
        public byte[] Data { get; }

        public byte? SW1 { get; }

        public byte? SW2 { get; }

        public ushort? SW1SW2 { get; }

        public override string ToString()
        {
            var stringBuilder = new StringBuilder();
            if (_RespApdu != null && _RespApdu.Length > 0)
            {
                stringBuilder.Append(HexFormatting.Dump("<-- R-APDU: 0x", _RespApdu, RespLength, 16,
                    ValueFormat.HexAscii));
                stringBuilder.Append(Environment.NewLine);
                stringBuilder.Append($"    SW1SW2: 0x{SW1SW2:X04} ");
            }
            return stringBuilder.ToString();
        }
    }
}
