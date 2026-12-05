using System;

namespace Stosan.Smartcard.EID
{
    /// <summary>
    ///     Answer of the GET CARD DATA command (80 E4 00 00 1C): chip, OS and applet versions and the life cycle.
    ///     See "Reference Manual Belpic V1.7/V1.8" in Documentation/README.md. No PIN is needed.
    /// </summary>
    public class CardInfo
    {
        /// <summary>Length of the answer without PIN counters (P2 = 00).</summary>
        internal const int Length = 0x1C;

        private CardInfo()
        {
        }

        /// <summary>ATR of the card, as hex with spaces.</summary>
        public string Atr { get; internal set; }

        /// <summary>
        ///     Serial number of the chip (16 bytes, hex): 2 bytes for Gemalto, 2 for the chip
        ///     manufacturer, 12 that identify the chip. Unique per card, so it is not logged.
        /// </summary>
        public string SerialNumber { get; private set; }

        public byte ComponentCode { get; private set; }

        public byte OsNumber { get; private set; }

        public byte OsVersion { get; private set; }

        public byte SoftmaskNumber { get; private set; }

        public byte SoftmaskVersion { get; private set; }

        /// <summary>Applet version as a byte: 0x17 = applet 1.7, 0x18 = applet 1.8.</summary>
        public byte AppletVersion { get; private set; }

        public ushort GlobalOsVersion { get; private set; }

        public byte AppletInterfaceVersion { get; private set; }

        public byte Pkcs1Support { get; private set; }

        public byte KeyExchangeVersion { get; private set; }

        public byte LifeCycle { get; private set; }

        /// <summary>Applet version as text, e.g. "1.7".</summary>
        public string AppletVersionText
        {
            get { return $"{AppletVersion >> 4}.{AppletVersion & 0x0F}"; }
        }

        /// <summary>Meaning of <see cref="LifeCycle" />; the codes changed with applet 1.7.</summary>
        public string LifeCycleText
        {
            get
            {
                if (AppletVersion >= 0x17)
                {
                    switch (LifeCycle)
                    {
                        case 0x07: return "Selectable (not personalised)";
                        case 0x0F: return "Personalised";
                    }
                }
                else
                {
                    // Codes of the older BELPIC application (public user specification v2.0, 2004).
                    switch (LifeCycle)
                    {
                        case 0x0F: return "Deactivated";
                        case 0x8A: return "Activated";
                        case 0xFF: return "Locked";
                    }
                }

                return $"unknown (0x{LifeCycle:X2})";
            }
        }

        internal static CardInfo Parse(byte[] data)
        {
            if (data == null || data.Length < Length)
                throw new ArgumentException($"GET CARD DATA needs {Length} bytes, got {data?.Length ?? 0}");

            return new CardInfo
            {
                SerialNumber = Compat.ToHex(data.AsSpan(0, 16).ToArray()),
                ComponentCode = data[16],
                OsNumber = data[17],
                OsVersion = data[18],
                SoftmaskNumber = data[19],
                SoftmaskVersion = data[20],
                AppletVersion = data[21],
                GlobalOsVersion = (ushort) ((data[22] << 8) | data[23]),
                AppletInterfaceVersion = data[24],
                Pkcs1Support = data[25],
                KeyExchangeVersion = data[26],
                LifeCycle = data[27]
            };
        }

        /// <summary>Everything except the serial number, for the trace.</summary>
        internal string ToTraceString()
        {
            return $"applet {AppletVersionText}, global OS 0x{GlobalOsVersion:X4}, interface 0x{AppletInterfaceVersion:X2}, " +
                   $"component 0x{ComponentCode:X2}, OS {OsNumber:X2}/{OsVersion:X2}, softmask {SoftmaskNumber:X2}/{SoftmaskVersion:X2}, " +
                   $"PKCS#1 0x{Pkcs1Support:X2}, key exchange 0x{KeyExchangeVersion:X2}, life cycle 0x{LifeCycle:X2} ({LifeCycleText})";
        }
    }
}
