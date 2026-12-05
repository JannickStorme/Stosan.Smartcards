using System;
using System.Diagnostics;

namespace Stosan.Smartcard.Apdu
{
    public class ApduException : ApplicationException
    {
        private readonly string _Message;

        public ApduException(bool enableTrace, int readerRetValue, ushort expectedSw1Sw2, ushort? responseSw1Sw2)
        {
            ReaderRetValue = readerRetValue;
            ExpectedSw1Sw2 = expectedSw1Sw2;
            ResponseSw1Sw2 = responseSw1Sw2;
            if (readerRetValue == 0)
            {
                _Message = "Error: Response SW1SW2 did not match the expected value!";
                _Message += Environment.NewLine;
                ushort? nullable = responseSw1Sw2;
                if ((nullable.HasValue ? nullable.GetValueOrDefault() : new int?()).HasValue)
                    _Message += $"Response SW1SW2: 0x{responseSw1Sw2:X04} ";
                else
                    _Message += "Response SW1SW2: none";
                _Message += Environment.NewLine;
                _Message += $"Expected SW1SW2: 0x{expectedSw1Sw2:X04} ";
                Trace.WriteLineIf(enableTrace, _Message);
            }
            else
                _Message = $"Reader Error: 0x{readerRetValue:X04}";
        }

        public override string Message => _Message;

        public int ReaderRetValue { get; }

        public ushort ExpectedSw1Sw2 { get; }

        public ushort? ResponseSw1Sw2 { get; }
    }
}