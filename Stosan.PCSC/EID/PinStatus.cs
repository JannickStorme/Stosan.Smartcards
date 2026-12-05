namespace Stosan.Smartcard.EID
{
    /// <summary>
    ///     How many tries the card holder PIN has left. Asked without a PIN, in a way that never
    ///     lowers the counter (see <see cref="EidReader.ReadPinStatus" />).
    /// </summary>
    public class PinStatus
    {
        internal PinStatus(int? triesLeft, bool verified, string method)
        {
            TriesLeft = triesLeft;
            Verified = verified;
            Method = method;
        }

        /// <summary>Tries left (0 = blocked), or null when the card does not tell.</summary>
        public int? TriesLeft { get; }

        /// <summary>True when the PIN has already been entered in this session (the card does not give the count then).</summary>
        public bool Verified { get; }

        public bool Blocked
        {
            get { return TriesLeft == 0; }
        }

        /// <summary>Which command gave the answer.</summary>
        public string Method { get; }

        public override string ToString()
        {
            if (Verified) return "PIN already verified in this session";
            if (TriesLeft == null) return "unknown (the card does not tell)";
            if (Blocked) return "BLOCKED";
            return TriesLeft == 1 ? "1 try left" : $"{TriesLeft} tries left";
        }
    }
}
