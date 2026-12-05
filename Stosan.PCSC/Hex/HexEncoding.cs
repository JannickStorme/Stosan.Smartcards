using System;

namespace Stosan.Smartcard.Hex
{
    internal class HexEncoding
    {
        private const int MaxLenPlaceholder = 4;
        private static uint _lenPlaceholderValue;
        private static int _countPreFixTockenLenPlaceholder;
        private static int _countPostFixTockenLenPlaceholder;

        private HexEncoding()
        {
        }

        public static bool ReverseLenValueByteOrder { get; set; }

        private static bool IsEscapeChar(string value, int startindex)
        {
            var anyOf = new[]
            {
                '0',
                'a',
                'b',
                't',
                'n',
                'v',
                'f',
                'r',
                '"',
                '\'',
                '\\'
            };
            return startindex + 1 <= value.Length && value[startindex] == 92 &&
                   value[startindex + 1].ToString().IndexOfAny(anyOf) >= 0;
        }

        private static bool IsCrChar(char value)
        {
            return value == 13;
        }

        private static bool IsLfChar(char value)
        {
            return value == 10;
        }

        private static bool IsBlankChar(char value)
        {
            return value == 32;
        }

        private static bool IsOpenBracketChar(char value)
        {
            return value == 40;
        }

        private static bool IsCloseBracketChar(char value)
        {
            return value == 41;
        }

        private static bool IsDoubleQuoteChar(char value)
        {
            return value == 34;
        }

        private static bool IsLenPlaceholderChar(char value)
        {
            return value == 35;
        }

        private static bool IsCommentChar(char value)
        {
            var anyOf = new[]
            {
                '/'
            };
            return value.ToString().IndexOfAny(anyOf) >= 0;
        }

        public static int GetByteCount(string hexString)
        {
            int num1 = 0;
            int num2 = 0;
            int num3 = 0;
            int num4 = 0;
            int num5 = 0;
            int num6 = 0;
            int num7 = 0;
            int num8 = 0;
            _countPreFixTockenLenPlaceholder = 0;
            _countPostFixTockenLenPlaceholder = 0;
            if (string.IsNullOrEmpty(hexString))
                throw new ArgumentNullException(nameof(hexString));
            if (hexString.Equals(""))
                return 0;
            for (int startindex = 0; startindex < hexString.Length; ++startindex)
            {
                char ch = hexString[startindex];
                if (num8 == 0)
                {
                    if (HexUtil.IsHexChar(ch))
                        ++num1;
                    else if (!IsBlankChar(ch) && !IsCrChar(ch) && !IsLfChar(ch))
                    {
                        if (IsDoubleQuoteChar(ch))
                        {
                            ++num5;
                            num8 = 1;
                        }
                        else if (IsLenPlaceholderChar(ch))
                        {
                            if (_countPreFixTockenLenPlaceholder == 0)
                            {
                                ++_countPreFixTockenLenPlaceholder;
                                num8 = 2;
                            }
                            else
                            {
                                if (num7 != 1)
                                    throw new ArgumentException(" ) expected");
                                ++_countPostFixTockenLenPlaceholder;
                            }
                        }
                        else if (IsOpenBracketChar(ch) && num6 == 0)
                        {
                            ++num6;
                            num3 = num1;
                            num4 = num2;
                        }
                        else if (IsCloseBracketChar(ch) && num7 == 0)
                        {
                            ++num7;
                            _lenPlaceholderValue = (uint) (num1 - num3)/2U;
                            _lenPlaceholderValue += (uint) (num2 - num4);
                        }
                        else
                        {
                            if (!IsCommentChar(ch))
                                throw new ArgumentException("Incorrect character " + ch +
                                                            " detected within the hexString.");
                            break;
                        }
                    }
                }
                else if (num8 == 1)
                {
                    if (IsDoubleQuoteChar(ch))
                    {
                        ++num5;
                        num8 = 0;
                    }
                    else if (!IsCrChar(ch) && !IsLfChar(ch))
                    {
                        if (IsEscapeChar(hexString, startindex))
                        {
                            ++startindex;
                            ++num2;
                        }
                        else
                            ++num2;
                    }
                }
                else
                {
                    if (num8 != 2)
                        throw new ApplicationException("HexEncoding unknown error");
                    if (IsLenPlaceholderChar(ch) && _countPreFixTockenLenPlaceholder < MaxLenPlaceholder)
                        ++_countPreFixTockenLenPlaceholder;
                    else if (HexUtil.IsHexChar(ch))
                    {
                        ++num1;
                        num8 = 0;
                    }
                    else if (!IsBlankChar(ch) && !IsCrChar(ch) && !IsLfChar(ch))
                    {
                        if (IsDoubleQuoteChar(ch))
                        {
                            ++num5;
                            num8 = 1;
                        }
                        else if (IsOpenBracketChar(ch) && num6 == 0)
                        {
                            ++num6;
                            num3 = num1;
                            num4 = num2;
                            num8 = 0;
                        }
                        else
                        {
                            if (ch == 35)
                                throw new ArgumentException(
                                    "The maximal number of # length placeholder characters is " + MaxLenPlaceholder +
                                    ".");
                            throw new ArgumentException(" ( expected");
                        }
                    }
                }
            }
            if (num1%2 != 0)
                throw new ArgumentException("Odd number of hex digits required.");
            if (num5%2 != 0)
                throw new ArgumentException("\" expected");
            if (_countPreFixTockenLenPlaceholder > MaxLenPlaceholder)
                throw new ArgumentException("Incorrect Number of # length placeholder characters.");
            if (_countPreFixTockenLenPlaceholder > 0 && num6 != 1)
                throw new ArgumentException(" ( expected");
            if (_countPreFixTockenLenPlaceholder > 0 && num7 != 1)
                throw new ArgumentException(" ) expected");
            if (_countPostFixTockenLenPlaceholder > 0 &&
                _countPostFixTockenLenPlaceholder != _countPreFixTockenLenPlaceholder)
                throw new ArgumentException(" The number of Postfix # and Prefix # must be equal.");
            return num1/2 + _countPreFixTockenLenPlaceholder + _countPostFixTockenLenPlaceholder + num2;
        }

        public static byte[] GetBytes(string hexString)
        {
            int num1 = 0;
            int dstOffset = 0;
            bool flag = false;
            if (hexString.Equals(null))
                throw new ArgumentNullException(nameof(hexString));
            if (hexString.Equals(""))
                return null;
            var numArray1 = new byte[GetByteCount(hexString)];
            for (int startindex = 0; startindex < hexString.Length; ++startindex)
            {
                char ch = hexString[startindex];
                if (num1 == 0)
                {
                    if (!IsBlankChar(ch) && !IsCrChar(ch) && !IsLfChar(ch) && !IsOpenBracketChar(ch))
                    {
                        if (HexUtil.IsHexChar(ch))
                        {
                            if (!HexUtil.IsHexChar(hexString[startindex + 1]))
                                throw new ArgumentException("Correct format of hex digits required.");
                            numArray1[dstOffset++] = HexUtil.HexToByte(hexString, startindex++);
                        }
                        else if (IsDoubleQuoteChar(ch))
                            num1 = 1;
                        else if (IsLenPlaceholderChar(ch))
                        {
                            if (!flag)
                            {
                                byte[] numArray2 = _lenPlaceholderValue.UintToByteArray(ReverseLenValueByteOrder);
                                if (numArray2.Length > _countPreFixTockenLenPlaceholder)
                                    throw new ArgumentException("To less # length placeholder characters.");
                                int num2 = _countPreFixTockenLenPlaceholder - numArray2.Length;
                                if (!ReverseLenValueByteOrder)
                                    Buffer.BlockCopy(numArray2, 0, numArray1, dstOffset + num2, numArray2.Length);
                                else
                                    Buffer.BlockCopy(numArray2, 0, numArray1, dstOffset, numArray2.Length);
                                dstOffset += _countPreFixTockenLenPlaceholder;
                                flag = true;
                            }
                        }
                        else if (IsCloseBracketChar(ch))
                        {
                            flag = false;
                        }
                        else
                        {
                            if (!IsCommentChar(ch))
                                throw new ArgumentException("Incorrect character " + ch +
                                                            " detected within the hexString.");
                            break;
                        }
                    }
                }
                else if (num1 == 1)
                {
                    if (IsDoubleQuoteChar(ch))
                        num1 = 0;
                    else if (!IsCrChar(ch) && !IsLfChar(ch))
                    {
                        if (IsEscapeChar(hexString, startindex))
                        {
                            switch (hexString[++startindex])
                            {
                                case 'n':
                                    numArray1[dstOffset++] = 10;
                                    continue;
                                case 'r':
                                    numArray1[dstOffset++] = 13;
                                    continue;
                                case 't':
                                    numArray1[dstOffset++] = 9;
                                    continue;
                                case 'v':
                                    numArray1[dstOffset++] = 11;
                                    continue;
                                case 'a':
                                    numArray1[dstOffset++] = 7;
                                    continue;
                                case 'b':
                                    numArray1[dstOffset++] = 8;
                                    continue;
                                case 'f':
                                    numArray1[dstOffset++] = 12;
                                    continue;
                                case '0':
                                    numArray1[dstOffset++] = 0;
                                    continue;
                                case '\\':
                                    numArray1[dstOffset++] = 92;
                                    continue;
                                case '"':
                                    numArray1[dstOffset++] = 34;
                                    continue;
                                case '\'':
                                    numArray1[dstOffset++] = 39;
                                    continue;
                                default:
                                    continue;
                            }
                        }
                        numArray1[dstOffset++] = Convert.ToByte(hexString[startindex]);
                    }
                }
            }
            return numArray1;
        }
    }
}