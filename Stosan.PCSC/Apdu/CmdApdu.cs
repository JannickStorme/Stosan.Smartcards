using System;
using System.Collections.Generic;
using System.Text;
using Stosan.Smartcard.Hex;

namespace Stosan.Smartcard.Apdu
{
    /// <summary>A command APDU: CLA INS P1 P2 [Lc data] [Le].</summary>
    internal class CmdApdu
    {
        private byte[] _Data;
        private int? _Lc;
        private int? _Le;

        public CmdApdu(byte[] cmdApduBuffer)
        {
            SetValue(cmdApduBuffer);
        }

        public byte CLA { get; set; }

        public byte INS { get; set; }

        public byte P1 { get; set; }

        public byte P2 { get; set; }

        public int? Lc
        {
            get { return _Lc; }
            set
            {
                if (value.HasValue)
                {
                    int? nullable = _Lc;
                    _Lc = (nullable.GetValueOrDefault() != 0 ? 0 : (nullable.HasValue ? 1 : 0)) != 0 ? new int?() : value;
                }
                else
                    _Lc = new int?();
            }
        }

        public int? Le
        {
            get { return _Le; }
            set { _Le = value.HasValue ? value : new int?(); }
        }

        public byte[] Data
        {
            get { return _Data; }
            set
            {
                _Data = value;
                Lc = value == null ? new int?() : value.Length;
            }
        }

        public byte[] GetBytes()
        {
            var list1 = new List<byte>();
            bool flag = false;
            list1.Add(CLA);
            list1.Add(INS);
            list1.Add(P1);
            list1.Add(P2);
            int? nullable;
            if (Lc.HasValue)
            {
                nullable = Lc;
                if ((nullable.GetValueOrDefault() > byte.MaxValue ? 0 : (nullable.HasValue ? 1 : 0)) != 0)
                {
                    List<byte> list2 = list1;
                    nullable = Lc;
                    int num =
                        (byte) (nullable.HasValue ? nullable.GetValueOrDefault() & byte.MaxValue : new int?()).Value;
                    list2.Add((byte) num);
                }
                else
                {
                    flag = true;
                    list1.Add(0);
                    List<byte> list2 = list1;
                    nullable = Lc;
                    nullable = nullable.HasValue ? nullable.GetValueOrDefault() & 65280 : new int?();
                    int num1 = (byte) (nullable.HasValue ? nullable.GetValueOrDefault() >> 8 : new int?()).Value;
                    list2.Add((byte) num1);
                    List<byte> list3 = list1;
                    nullable = Lc;
                    int num2 =
                        (byte) (nullable.HasValue ? nullable.GetValueOrDefault() & byte.MaxValue : new int?()).Value;
                    list3.Add((byte) num2);
                }
                int index = 0;
                while (true)
                {
                    int num = index;
                    nullable = Lc;
                    if (num < nullable.GetValueOrDefault() && nullable.HasValue)
                    {
                        list1.Add(Data[index]);
                        ++index;
                    }
                    else
                        break;
                }
            }
            nullable = Le;
            if (nullable.HasValue)
            {
                int num1;
                if (!flag)
                {
                    nullable = Le;
                    num1 = (nullable.GetValueOrDefault() > 256 ? 0 : (nullable.HasValue ? 1 : 0)) == 0 ? 1 : 0;
                }
                else
                    num1 = 1;
                if (num1 == 0)
                {
                    nullable = Le;
                    if ((nullable.GetValueOrDefault() != 256 ? 0 : (nullable.HasValue ? 1 : 0)) != 0)
                    {
                        list1.Add(0);
                    }
                    else
                    {
                        List<byte> list2 = list1;
                        nullable = Le;
                        int num2 =
                            (byte) (nullable.HasValue ? nullable.GetValueOrDefault() & byte.MaxValue : new int?()).Value;
                        list2.Add((byte) num2);
                    }
                }
                else
                {
                    nullable = Le;
                    if ((nullable.GetValueOrDefault() != 65536 ? 0 : (nullable.HasValue ? 1 : 0)) != 0)
                    {
                        if (!flag)
                        {
                            list1.Add(0);
                            list1.Add(0);
                            list1.Add(0);
                        }
                        else
                        {
                            list1.Add(0);
                            list1.Add(0);
                        }
                    }
                    else if (!flag)
                    {
                        list1.Add(0);
                        List<byte> list2 = list1;
                        nullable = Le;
                        nullable = nullable.HasValue ? nullable.GetValueOrDefault() & 65280 : new int?();
                        int num2 = (byte) (nullable.HasValue ? nullable.GetValueOrDefault() >> 8 : new int?()).Value;
                        list2.Add((byte) num2);
                        List<byte> list3 = list1;
                        nullable = Le;
                        int num3 =
                            (byte) (nullable.HasValue ? nullable.GetValueOrDefault() & byte.MaxValue : new int?()).Value;
                        list3.Add((byte) num3);
                    }
                    else
                    {
                        List<byte> list2 = list1;
                        nullable = Le;
                        nullable = nullable.HasValue ? nullable.GetValueOrDefault() & 65280 : new int?();
                        int num2 = (byte) (nullable.HasValue ? nullable.GetValueOrDefault() >> 8 : new int?()).Value;
                        list2.Add((byte) num2);
                        List<byte> list3 = list1;
                        nullable = Le;
                        int num3 =
                            (byte) (nullable.HasValue ? nullable.GetValueOrDefault() & byte.MaxValue : new int?()).Value;
                        list3.Add((byte) num3);
                    }
                }
            }
            return list1.ToArray();
        }

        public void SetValue(byte[] cmdApduBuffer)
        {
            if (cmdApduBuffer == null)
                throw new ArgumentNullException(nameof(cmdApduBuffer));
            if (cmdApduBuffer.Length < 4)
                throw new ArgumentOutOfRangeException(nameof(cmdApduBuffer), "The minimum APDU length is 4 bytes!");
            CLA = cmdApduBuffer[0];
            INS = cmdApduBuffer[1];
            P1 = cmdApduBuffer[2];
            P2 = cmdApduBuffer[3];
            Lc = new int?();
            Data = null;
            Le = new int?();
            if (cmdApduBuffer.Length == 4)
                return;
            if (cmdApduBuffer.Length == 5)
            {
                if (cmdApduBuffer[4] == 0)
                    Le = 256;
                else
                    Le = cmdApduBuffer[4];
            }
            else if (cmdApduBuffer.Length > 5 && cmdApduBuffer[4] != 0)
            {
                Lc = cmdApduBuffer[4];
                int? nullable = Lc;
                if ((nullable.GetValueOrDefault() != 0 ? 0 : (nullable.HasValue ? 1 : 0)) != 0)
                    throw new ArgumentOutOfRangeException(nameof(cmdApduBuffer), "APDU format error!");
                int length1 = cmdApduBuffer.Length;
                nullable = Lc;
                nullable = nullable.HasValue ? 5 + nullable.GetValueOrDefault() : new int?();
                if ((length1 != nullable.GetValueOrDefault() ? 0 : (nullable.HasValue ? 1 : 0)) != 0)
                {
                    nullable = Lc;
                    Data = new byte[nullable.Value];
                    int index = 0;
                    while (true)
                    {
                        int num = index;
                        nullable = Lc;
                        if (num < nullable.GetValueOrDefault() && nullable.HasValue)
                        {
                            Data[index] = cmdApduBuffer[5 + index];
                            ++index;
                        }
                        else
                            break;
                    }
                }
                else
                {
                    int length2 = cmdApduBuffer.Length;
                    nullable = Lc;
                    nullable = nullable.HasValue ? 6 + nullable.GetValueOrDefault() : new int?();
                    if ((length2 != nullable.GetValueOrDefault() ? 0 : (nullable.HasValue ? 1 : 0)) == 0)
                        throw new ArgumentOutOfRangeException(nameof(cmdApduBuffer), "APDU format error!");
                    Le = cmdApduBuffer[cmdApduBuffer.Length - 1] != 0 ? cmdApduBuffer[cmdApduBuffer.Length - 1] : 256;
                    nullable = Lc;
                    Data = new byte[nullable.Value];
                    int index = 0;
                    while (true)
                    {
                        int num = index;
                        nullable = Lc;
                        if (num < nullable.GetValueOrDefault() && nullable.HasValue)
                        {
                            Data[index] = cmdApduBuffer[5 + index];
                            ++index;
                        }
                        else
                            break;
                    }
                }
            }
            else if (cmdApduBuffer.Length == 7 && cmdApduBuffer[4] == 0)
            {
                if (cmdApduBuffer[5] == 0 && cmdApduBuffer[6] == 0)
                    Le = 65536;
                else
                    Le = cmdApduBuffer[5]*256 + cmdApduBuffer[6];
            }
            else
            {
                if (cmdApduBuffer.Length <= 7 || cmdApduBuffer[4] != 0)
                    throw new ArgumentOutOfRangeException(nameof(cmdApduBuffer), "APDU format error!");
                Lc = cmdApduBuffer[5]*256 + cmdApduBuffer[6];
                int? nullable = Lc;
                if ((nullable.GetValueOrDefault() != 0 ? 0 : (nullable.HasValue ? 1 : 0)) != 0)
                    throw new ArgumentOutOfRangeException(nameof(cmdApduBuffer), "APDU format error!");
                int length1 = cmdApduBuffer.Length;
                nullable = _Lc;
                nullable = nullable.HasValue ? 7 + nullable.GetValueOrDefault() : new int?();
                if ((length1 != nullable.GetValueOrDefault() ? 0 : (nullable.HasValue ? 1 : 0)) != 0)
                {
                    nullable = Lc;
                    Data = new byte[nullable.Value];
                    int index = 0;
                    while (true)
                    {
                        int num = index;
                        nullable = Lc;
                        if (num < nullable.GetValueOrDefault() && nullable.HasValue)
                        {
                            Data[index] = cmdApduBuffer[7 + index];
                            ++index;
                        }
                        else
                            break;
                    }
                }
                else
                {
                    int length2 = cmdApduBuffer.Length;
                    nullable = _Lc;
                    nullable = nullable.HasValue ? 9 + nullable.GetValueOrDefault() : new int?();
                    if ((length2 != nullable.GetValueOrDefault() ? 0 : (nullable.HasValue ? 1 : 0)) == 0)
                        throw new ArgumentOutOfRangeException(nameof(cmdApduBuffer), "APDU format error!");
                    Le = cmdApduBuffer[cmdApduBuffer.Length - 2] != 0 || cmdApduBuffer[cmdApduBuffer.Length - 1] != 0
                        ? cmdApduBuffer[cmdApduBuffer.Length - 2]*256 + cmdApduBuffer[cmdApduBuffer.Length - 1]
                        : 65536;
                    nullable = Lc;
                    Data = new byte[nullable.Value];
                    int index = 0;
                    while (true)
                    {
                        int num = index;
                        nullable = _Lc;
                        if (num < nullable.GetValueOrDefault() && nullable.HasValue)
                        {
                            Data[index] = cmdApduBuffer[7 + index];
                            ++index;
                        }
                        else
                            break;
                    }
                }
            }
        }

        public override string ToString()
        {
            var stringBuilder = new StringBuilder();
            byte[] bytes = GetBytes();
            stringBuilder.Append(HexFormatting.Dump("--> C-APDU: 0x", bytes, bytes.Length, 16, ValueFormat.HexAscii));
            return stringBuilder.ToString();
        }
    }
}