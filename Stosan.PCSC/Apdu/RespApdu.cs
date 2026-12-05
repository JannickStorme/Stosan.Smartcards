using System;
using System.Text;
using Stosan.Smartcard.Hex;

namespace Stosan.Smartcard.Apdu
{
    internal class RespApdu : IRespApdu
    {
        public const int SW_LENGTH = 2;
        private readonly byte[] _RespApdu;
        private readonly ushort? _Sw1Sw2 = new ushort?();

        public RespApdu(byte[] respApdu)
            : this(respApdu, respApdu.Length)
        {
        }

        public RespApdu(int readStatus, byte[] respApdu)
            : this(readStatus, respApdu, respApdu.Length)
        {
        }

        public RespApdu(string respApdu)
            : this(HexEncoding.GetBytes(respApdu), HexEncoding.GetBytes(respApdu).Length)
        {
        }

        public RespApdu(int readStatus, string respApdu)
            : this(readStatus, HexEncoding.GetBytes(respApdu), HexEncoding.GetBytes(respApdu).Length)
        {
        }

        public RespApdu(byte[] respApdu, int length)
        {
            if (respApdu == null || length < 2)
                return;
            _RespApdu = respApdu;
            RespLength = length;
            if (RespLength > 2)
            {
                Data = new byte[RespLength - 2];
                for (int index = 0; index < RespLength - 2; ++index)
                    Data[index] = respApdu[index];
            }
            SW1 = respApdu[RespLength - 2];
            SW2 = respApdu[RespLength - 1];
            byte? nullable1 = SW1;
            int? nullable2 = nullable1.HasValue ? nullable1.GetValueOrDefault() << 8 : new int?();
            nullable1 = SW2;
            _Sw1Sw2 = (ushort) (nullable2.HasValue & nullable1.HasValue
                        ? nullable2.GetValueOrDefault() | nullable1.GetValueOrDefault()
                        : new int?()).Value;
        }

        public RespApdu(int readStatus, byte[] respApdu, int respLength)
            : this(respApdu, respLength)
        {
            ReaderStatus = readStatus;
        }

        #region IRespApdu Members

        public int RespLength { get; }

        public byte[] Data { get; }

        public byte? SW1 { get; } = new byte?();

        public byte? SW2 { get; set; } = new byte?();

        public ushort? SW1SW2 => _Sw1Sw2;

        public int ReaderStatus { get; }

        public override int GetHashCode()
        {
            return _RespApdu.GetHashCode();
        }

        public override bool Equals(object obj)
        {
            return obj != null && GetType() == obj.GetType() && this == (RespApdu) obj;
        }

        public override string ToString()
        {
            var stringBuilder = new StringBuilder();
            if (_RespApdu != null && _RespApdu.Length > 0)
            {
                stringBuilder.Append(HexFormatting.Dump("<-- R-APDU: 0x", _RespApdu, RespLength, 16,
                    ValueFormat.HexAscii));
                stringBuilder.Append(Environment.NewLine);
                stringBuilder.Append($"    SW1SW2: 0x{_Sw1Sw2:X04} ");
            }
            if (ReaderStatus != 0)
            {
                stringBuilder.Append(Environment.NewLine);
                stringBuilder.Append($"    Reader Status: 0x{ReaderStatus:X08} ");
            }
            return stringBuilder.ToString();
        }

        #endregion

        public static bool operator ==(RespApdu obj1, RespApdu obj2)
        {
            return ApduUtil.DataAreEqual(obj1._RespApdu, obj2._RespApdu);
        }

        public static bool operator !=(RespApdu obj1, RespApdu obj2)
        {
            return !(obj1 == obj2);
        }
    }
}