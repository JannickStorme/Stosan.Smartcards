using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Stosan.Smartcard.EID
{
    /// <summary>
    ///     Checks that the identity and address files are signed by the National Register (RRN), offline:
    ///     EF(SGN#ID) (4032) signs EF(ID#RN) (4031); EF(SGN#Address) (4034) signs EF(ID#Address) (4033) without its
    ///     trailing zero bytes, followed by EF(SGN#ID). The public key is in the RRN certificate (503C), which must be
    ///     signed by the Belgium Root CA. See "Belgian Electronic Identity Card content" v5.4, sections 6.2.3 and 6.2.5.
    /// </summary>
    public class RrnSignatureCheck
    {
        /// <summary>True: the identity file is signed by the RRN. False: the signature does not match. Null: not checked.</summary>
        public bool? IdentityValid { get; private set; }

        /// <summary>True: the address file is signed by the RRN. False: the signature does not match. Null: not checked.</summary>
        public bool? AddressValid { get; private set; }

        /// <summary>The algorithm that matched, e.g. "RSA PKCS#1 v1.5 SHA256" or "ECDSA SHA384".</summary>
        public string Algorithm { get; private set; }

        /// <summary>True when the RRN certificate is signed by a root CA (see <see cref="ChainText" />).</summary>
        public bool? ChainValid { get; private set; }

        /// <summary>How the RRN certificate was checked, in words.</summary>
        public string ChainText { get; private set; }

        internal static RrnSignatureCheck Check(byte[] identity, byte[] identitySignature, byte[] address,
            byte[] addressSignature, EidCertificates certificates)
        {
            var result = new RrnSignatureCheck();
            var rrn = certificates?.Rrn;
            if (rrn == null)
            {
                result.ChainText = "no RRN certificate on the card";
                return result;
            }

            CheckChain(result, rrn, certificates.Root);

            if (identity != null && identitySignature != null)
            {
                result.IdentityValid = Verify(rrn, Variants(identity, TrimTrailingZeros(identity)), identitySignature, out var algorithm);
                result.Algorithm = algorithm;

                if (address != null && addressSignature != null)
                {
                    // The address signature covers the address without trailing zeros + the identity signature.
                    var addressData = TrimTrailingZeros(address);
                    var data = SignatureVariants(rrn, identitySignature).Select(s => addressData.Concat(s).ToArray());
                    result.AddressValid = Verify(rrn, data, addressSignature, out algorithm);
                    if (result.Algorithm == null) result.Algorithm = algorithm;
                }
            }

            return result;
        }

        /// <summary>
        ///     Is the RRN certificate signed by the Belgium Root CA? First against the roots Windows trusts,
        ///     then only against the root on the card (that proves less: the card brings its own root).
        ///     Expired certificates are accepted: the files were signed when the card was made.
        /// </summary>
        private static void CheckChain(RrnSignatureCheck result, X509Certificate2 rrn, X509Certificate2 cardRoot)
        {
            var flags = X509VerificationFlags.IgnoreNotTimeValid | X509VerificationFlags.IgnoreCtlNotTimeValid;
            using (var chain = new X509Chain())
            {
                chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
                chain.ChainPolicy.VerificationFlags = flags;
                if (cardRoot != null) chain.ChainPolicy.ExtraStore.Add(cardRoot);
                if (chain.Build(rrn))
                {
                    result.ChainValid = true;
                    result.ChainText = $"signed by {RootName(chain)}, trusted by Windows";
                    return;
                }
            }

            if (cardRoot == null)
            {
                result.ChainValid = false;
                result.ChainText = "no root certificate on the card and not trusted by Windows";
                return;
            }

            using (var chain = new X509Chain())
            {
                chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
                chain.ChainPolicy.VerificationFlags = flags;
                chain.ChainPolicy.TrustMode = X509ChainTrustMode.CustomRootTrust;
                chain.ChainPolicy.CustomTrustStore.Add(cardRoot);
                var ok = chain.Build(rrn);
                result.ChainValid = ok;
                result.ChainText = ok
                    ? $"signed by {RootName(chain)} from the card (that root is not in the Windows store)"
                    : "not signed by the root on the card: " +
                      string.Join(", ", chain.ChainStatus.Select(s => s.Status.ToString()).Distinct());
            }
        }

        private static string RootName(X509Chain chain)
        {
            var root = chain.ChainElements[chain.ChainElements.Count - 1].Certificate;
            return root.GetNameInfo(X509NameType.SimpleName, false);
        }

        /// <summary>Tries the data variants with the algorithms that fit the key in the certificate.</summary>
        private static bool? Verify(X509Certificate2 certificate, IEnumerable<byte[]> dataVariants, byte[] signatureFile, out string algorithm)
        {
            algorithm = null;
            var variants = dataVariants.ToList();

            using (var rsa = certificate.GetRSAPublicKey())
            {
                if (rsa != null)
                {
                    // The signature is as long as the key; the file may be longer.
                    var length = rsa.KeySize / 8;
                    if (signatureFile.Length < length) return false;
                    var signature = signatureFile.AsSpan(0, length).ToArray();
                    foreach (var hash in new[] {HashAlgorithmName.SHA256, HashAlgorithmName.SHA1, HashAlgorithmName.SHA384})
                    foreach (var data in variants)
                    {
                        if (rsa.VerifyData(data, signature, hash, RSASignaturePadding.Pkcs1))
                        {
                            algorithm = $"RSA {rsa.KeySize} PKCS#1 v1.5 {hash.Name}";
                            return true;
                        }
                    }

                    algorithm = $"RSA {rsa.KeySize}";
                    return false;
                }
            }

            using (var ecdsa = certificate.GetECDsaPublicKey())
            {
                if (ecdsa != null)
                {
                    // ASN.1 DER signature, padded with zero bytes to the length of the file.
                    var length = EidCertificates.DerLength(signatureFile);
                    if (length == 0) return false;
                    var signature = signatureFile.AsSpan(0, length).ToArray();
                    foreach (var hash in new[] {HashAlgorithmName.SHA384, HashAlgorithmName.SHA256})
                    foreach (var data in variants)
                    {
                        if (ecdsa.VerifyData(data, signature, hash, DSASignatureFormat.Rfc3279DerSequence))
                        {
                            algorithm = $"ECDSA P-{ecdsa.KeySize} {hash.Name}";
                            return true;
                        }
                    }

                    algorithm = $"ECDSA P-{ecdsa.KeySize}";
                    return false;
                }
            }

            algorithm = "unknown key type";
            return null;
        }

        /// <summary>The identity signature as it is appended for the address signature: the whole file or only the signature.</summary>
        private static IEnumerable<byte[]> SignatureVariants(X509Certificate2 rrn, byte[] signatureFile)
        {
            yield return signatureFile;
            using (var rsa = rrn.GetRSAPublicKey())
            {
                if (rsa != null && signatureFile.Length > rsa.KeySize / 8)
                    yield return signatureFile.AsSpan(0, rsa.KeySize / 8).ToArray();
            }
            var der = EidCertificates.DerLength(signatureFile);
            if (der > 0 && der < signatureFile.Length)
                yield return signatureFile.AsSpan(0, der).ToArray();
        }

        private static IEnumerable<byte[]> Variants(byte[] a, byte[] b)
        {
            yield return a;
            if (b.Length != a.Length) yield return b;
        }

        private static byte[] TrimTrailingZeros(byte[] data)
        {
            var end = data.Length;
            while (end > 0 && data[end - 1] == 0) end--;
            return data.AsSpan(0, end).ToArray();
        }

        internal string ToTraceString()
        {
            string Text(bool? v) => v == null ? "not checked" : v.Value ? "valid" : "INVALID";
            return $"identity signature {Text(IdentityValid)}, address signature {Text(AddressValid)}, " +
                   $"algorithm {Algorithm ?? "-"}, RRN certificate: {ChainText}";
        }
    }
}
