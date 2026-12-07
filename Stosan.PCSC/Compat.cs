using System;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Stosan.Smartcard
{
    /// <summary>
    ///     The few APIs that .NET 10 has and netstandard2.0 (.NET Framework 4.6.1+) does not.
    ///     On .NET 5 and later the built-in API is used; otherwise an own implementation.
    /// </summary>
    internal static class Compat
    {
        public static string ToHex(byte[] data)
        {
#if NET5_0_OR_GREATER
            return Convert.ToHexString(data);
#else
            return BitConverter.ToString(data).Replace("-", "");
#endif
        }

        /// <summary>A copy of the first <paramref name="length" /> bytes of <paramref name="data" />.</summary>
        public static byte[] FirstBytes(byte[] data, int length)
        {
            var result = new byte[length];
            Array.Copy(data, result, length);
            return result;
        }

        public static byte[] Hash(HashAlgorithmName name, byte[] data)
        {
#if NET5_0_OR_GREATER
            if (name == HashAlgorithmName.SHA1) return SHA1.HashData(data);
            if (name == HashAlgorithmName.SHA256) return SHA256.HashData(data);
            if (name == HashAlgorithmName.SHA384) return SHA384.HashData(data);
#else
            if (name == HashAlgorithmName.SHA1) using (var sha = SHA1.Create()) return sha.ComputeHash(data);
            if (name == HashAlgorithmName.SHA256) using (var sha = SHA256.Create()) return sha.ComputeHash(data);
            if (name == HashAlgorithmName.SHA384) using (var sha = SHA384.Create()) return sha.ComputeHash(data);
#endif
            throw new ArgumentException($"Hash {name.Name} is not supported", nameof(name));
        }

        /// <summary>Compares in a time that does not depend on where the arrays differ.</summary>
        public static bool FixedTimeEquals(byte[] a, byte[] b)
        {
#if NET5_0_OR_GREATER
            return CryptographicOperations.FixedTimeEquals(a, b);
#else
            if (a.Length != b.Length) return false;
            var diff = 0;
            for (var i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
#endif
        }

        public static X509Certificate2 LoadCertificate(byte[] der)
        {
#if NET9_0_OR_GREATER
            return X509CertificateLoader.LoadCertificate(der);
#else
            return new X509Certificate2(der);
#endif
        }

        /// <summary>Verifies an ECDSA signature in ASN.1 DER format (SEQUENCE of r and s).</summary>
        public static bool VerifyEcdsaDer(ECDsa ecdsa, byte[] data, byte[] derSignature, HashAlgorithmName hash)
        {
#if NET5_0_OR_GREATER
            return ecdsa.VerifyData(data, derSignature, hash, DSASignatureFormat.Rfc3279DerSequence);
#else
            // The old API wants r and s side by side, each as long as the key (IEEE P1363).
            var signature = DerToP1363(derSignature, (ecdsa.KeySize + 7) / 8);
            return signature != null && ecdsa.VerifyData(data, signature, hash);
#endif
        }

#if !NET5_0_OR_GREATER
        private static byte[] DerToP1363(byte[] der, int size)
        {
            var pos = 0;
            if (der.Length < 8 || der[pos++] != 0x30) return null;
            if (!ReadLength(der, ref pos, out _)) return null;
            var result = new byte[2 * size];
            for (var part = 0; part < 2; part++)
            {
                if (pos >= der.Length || der[pos++] != 0x02) return null;
                if (!ReadLength(der, ref pos, out var length) || pos + length > der.Length) return null;
                // Drop the leading zero bytes (sign byte), then right-align in its half.
                var start = pos;
                var count = length;
                while (count > 0 && der[start] == 0) { start++; count--; }
                if (count > size) return null;
                Buffer.BlockCopy(der, start, result, part * size + size - count, count);
                pos += length;
            }
            return result;
        }

        private static bool ReadLength(byte[] der, ref int pos, out int length)
        {
            length = 0;
            if (pos >= der.Length) return false;
            int first = der[pos++];
            if (first < 0x80) { length = first; return true; }
            var count = first & 0x7F;
            if (count == 0 || count > 2 || pos + count > der.Length) return false;
            for (var i = 0; i < count; i++) length = (length << 8) | der[pos++];
            return true;
        }
#endif

        /// <summary>
        ///     Builds the chain of <paramref name="certificate" /> with <paramref name="root" /> as the only trusted root,
        ///     not the roots of Windows. Expired certificates are accepted; revocation is not checked.
        /// </summary>
        public static bool BuildChainWithRoot(X509Certificate2 certificate, X509Certificate2 root, out X509Chain chain)
        {
            chain = new X509Chain();
            chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
            chain.ChainPolicy.VerificationFlags = X509VerificationFlags.IgnoreNotTimeValid | X509VerificationFlags.IgnoreCtlNotTimeValid;
#if NET5_0_OR_GREATER
            chain.ChainPolicy.TrustMode = X509ChainTrustMode.CustomRootTrust;
            chain.ChainPolicy.CustomTrustStore.Add(root);
            return chain.Build(certificate);
#else
            // No custom trust store: allow an unknown root, then demand that the chain ends in this root
            // and has no other problem.
            chain.ChainPolicy.VerificationFlags |= X509VerificationFlags.AllowUnknownCertificateAuthority;
            chain.ChainPolicy.ExtraStore.Add(root);
            if (!chain.Build(certificate)) return false;
            var last = chain.ChainElements[chain.ChainElements.Count - 1].Certificate;
            if (!last.RawData.SequenceEqual(root.RawData)) return false;
            foreach (X509ChainElement element in chain.ChainElements)
            foreach (var status in element.ChainElementStatus)
            {
                if (status.Status != X509ChainStatusFlags.UntrustedRoot &&
                    status.Status != X509ChainStatusFlags.NotTimeValid &&
                    status.Status != X509ChainStatusFlags.NoError)
                    return false;
            }
            return true;
#endif
        }
    }
}
