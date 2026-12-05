using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace Stosan.Smartcard.EID
{
    /// <summary>
    ///     The X.509 certificates on the card, in DF(BELPIC) = 3F00/DF00 ("Belgian Electronic Identity Card content",
    ///     section 4.3). They can be read without PIN. A certificate is null when its file is empty (only zero bytes).
    /// </summary>
    public class EidCertificates
    {
        /// <summary>File identifiers in DF00, in the order of the properties below.</summary>
        internal static readonly (ushort File, string Name)[] Files =
        {
            (0x5038, "Authentication"),
            (0x5039, "Signature"),
            (0x503A, "CA"),
            (0x503B, "Root CA"),
            (0x503C, "RRN")
        };

        /// <summary>Certificate #2 (5038): for logging in (authentication key).</summary>
        public X509Certificate2 Authentication { get; internal set; }

        /// <summary>Certificate #3 (5039): for legally binding signatures (non-repudiation key).</summary>
        public X509Certificate2 Signature { get; internal set; }

        /// <summary>Certificate #4 (503A): Citizen CA or Foreigner CA, signs #2 and #3.</summary>
        public X509Certificate2 Ca { get; internal set; }

        /// <summary>Certificate #6 (503B): Belgium Root CA, signs the CA and the RRN certificate.</summary>
        public X509Certificate2 Root { get; internal set; }

        /// <summary>Certificate #8 (503C): National Register (RRN), signs the identity and address files.</summary>
        public X509Certificate2 Rrn { get; internal set; }

        /// <summary>All certificates with their name, in file order (null ones included).</summary>
        public IEnumerable<(string Name, X509Certificate2 Certificate)> All()
        {
            yield return (Files[0].Name, Authentication);
            yield return (Files[1].Name, Signature);
            yield return (Files[2].Name, Ca);
            yield return (Files[3].Name, Root);
            yield return (Files[4].Name, Rrn);
        }

        internal void Set(ushort file, X509Certificate2 certificate)
        {
            switch (file)
            {
                case 0x5038: Authentication = certificate; break;
                case 0x5039: Signature = certificate; break;
                case 0x503A: Ca = certificate; break;
                case 0x503B: Root = certificate; break;
                case 0x503C: Rrn = certificate; break;
            }
        }

        /// <summary>
        ///     The certificate files are longer than the certificate: zero bytes are appended at personalisation.
        ///     The DER header tells the real length. Returns null for an empty file.
        /// </summary>
        internal static X509Certificate2 Parse(byte[] file)
        {
            var length = DerLength(file);
            if (length <= 0) return null;
            return X509CertificateLoader.LoadCertificate(file.AsSpan(0, length));
        }

        /// <summary>Total length (header + content) of the DER SEQUENCE at the start, or 0 when there is none.</summary>
        internal static int DerLength(byte[] data)
        {
            if (data == null || data.Length < 2 || data[0] != 0x30) return 0;
            int first = data[1];
            if (first < 0x80) return Math.Min(2 + first, data.Length);
            var count = first & 0x7F;
            if (count == 0 || count > 3 || data.Length < 2 + count) return 0;
            var length = 0;
            for (var i = 0; i < count; i++) length = (length << 8) | data[2 + i];
            var total = 2 + count + length;
            return total <= data.Length ? total : 0;
        }
    }
}
