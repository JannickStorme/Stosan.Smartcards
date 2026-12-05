using System.Diagnostics;

namespace Stosan.Smartcard
{
    /// <summary>
    ///     Switches the trace output of this library on or off. The output goes to
    ///     <see cref="Trace" />: add a <see cref="TraceListener" /> to send it to a file or a window.
    /// </summary>
    public static class SmartcardTrace
    {
        /// <summary>
        ///     Writes the PC/SC calls, the command APDUs, the status words and the steps of the
        ///     eID reader. Off by default. Set it before you create a reader.
        /// </summary>
        public static bool Enabled { get; set; }

        /// <summary>
        ///     Also writes the data the card sends back (hex and ASCII). Off by default:
        ///     on an eID card that data is personal (name, national number, address, photo).
        /// </summary>
        public static bool IncludeCardData { get; set; }

        internal static void Write(string message)
        {
            Trace.WriteLineIf(Enabled, message);
        }
    }
}
