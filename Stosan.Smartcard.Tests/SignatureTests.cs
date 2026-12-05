using System;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Stosan.Smartcard.EID;
using Xunit;
using static Stosan.Smartcard.Tests.TestData;

namespace Stosan.Smartcard.Tests
{
    /// <summary>
    ///     The National Register check with a made-up root CA and RRN certificate: the identity file is signed, the
    ///     address signature covers the address without its zero padding followed by the identity signature.
    /// </summary>
    public class SignatureTests
    {
        private static readonly DateTimeOffset From = DateTimeOffset.UtcNow.AddYears(-1);
        private static readonly DateTimeOffset Until = DateTimeOffset.UtcNow.AddYears(5);

        private static X509Certificate2 MakeRoot(RSA key)
        {
            var request = new CertificateRequest("CN=Test Root CA", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            request.CertificateExtensions.Add(new X509BasicConstraintsExtension(true, false, 0, true));
            request.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.KeyCertSign | X509KeyUsageFlags.CrlSign, true));
            return request.CreateSelfSigned(From, Until);
        }

        private static X509Certificate2 MakeRoot(ECDsa key)
        {
            var request = new CertificateRequest("CN=Test Root CA", key, HashAlgorithmName.SHA384);
            request.CertificateExtensions.Add(new X509BasicConstraintsExtension(true, false, 0, true));
            request.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.KeyCertSign | X509KeyUsageFlags.CrlSign, true));
            return request.CreateSelfSigned(From, Until);
        }

        private static X509Certificate2 Issue(CertificateRequest request, X509Certificate2 root)
        {
            request.CertificateExtensions.Add(new X509BasicConstraintsExtension(false, false, 0, false));
            request.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.DigitalSignature, true));
            using (var issued = request.Create(root, From.AddDays(1), Until.AddDays(-1), new byte[] {1, 2, 3, 4}))
            {
                // Like on the card: only the certificate, no private key.
                return EidCertificates.Parse(issued.RawData);
            }
        }

        private static EidCertificates Certificates(X509Certificate2 rrn, X509Certificate2 root)
        {
            var certificates = new EidCertificates();
            certificates.Set(0x503C, rrn);
            certificates.Set(0x503B, root == null ? null : EidCertificates.Parse(root.RawData));
            return certificates;
        }

        private static readonly byte[] IdentityData = IdentityFile();
        private static readonly byte[] AddressData = Pad(Tlv((0x01, Utf8("Straat 1")), (0x02, Utf8("9999")), (0x03, Utf8("Gemeente"))), 30);

        private static byte[] AddressSignedPart(byte[] identitySignature) =>
            AddressData.Take(AddressData.Length - 30).Concat(identitySignature).ToArray();

        [Fact]
        public void Rsa_ValidSignatures()
        {
            using (var rootKey = RSA.Create(2048))
            using (var rrnKey = RSA.Create(2048))
            using (var root = MakeRoot(rootKey))
            {
                var rrn = Issue(new CertificateRequest("CN=Test RRN", rrnKey, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1), root);
                var idSig = rrnKey.SignData(IdentityData, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                var addrSig = rrnKey.SignData(AddressSignedPart(idSig), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

                var check = RrnSignatureCheck.Check(IdentityData, idSig, AddressData, addrSig, Certificates(rrn, root));

                Assert.True(check.IdentityValid);
                Assert.True(check.AddressValid);
                Assert.Equal("RSA 2048 PKCS#1 v1.5 SHA256", check.Algorithm);
                Assert.True(check.ChainValid, check.ChainText);
                Assert.Contains("Test Root CA", check.ChainText);
            }
        }

        [Fact]
        public void Rsa_ChangedData_IsInvalid()
        {
            using (var rootKey = RSA.Create(2048))
            using (var rrnKey = RSA.Create(2048))
            using (var root = MakeRoot(rootKey))
            {
                var rrn = Issue(new CertificateRequest("CN=Test RRN", rrnKey, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1), root);
                var idSig = rrnKey.SignData(IdentityData, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                var addrSig = rrnKey.SignData(AddressSignedPart(idSig), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

                var changedIdentity = (byte[]) IdentityData.Clone();
                changedIdentity[20] ^= 1;
                var changedAddress = (byte[]) AddressData.Clone();
                changedAddress[3] ^= 1;

                var check = RrnSignatureCheck.Check(changedIdentity, idSig, changedAddress, addrSig, Certificates(rrn, root));
                Assert.False(check.IdentityValid);
                Assert.False(check.AddressValid);
            }
        }

        [Fact]
        public void Ecdsa_ValidSignatures_InPaddedDerFiles()
        {
            using (var rootKey = ECDsa.Create(ECCurve.NamedCurves.nistP384))
            using (var rrnKey = ECDsa.Create(ECCurve.NamedCurves.nistP384))
            using (var root = MakeRoot(rootKey))
            {
                var rrn = Issue(new CertificateRequest("CN=Test RRN", rrnKey, HashAlgorithmName.SHA384), root);
                // The card keeps the DER signature in a fixed-length file, padded with zero bytes.
                var idSig = Pad(P1363ToDer(rrnKey.SignData(IdentityData, HashAlgorithmName.SHA384)), 8);
                var addrSig = Pad(P1363ToDer(rrnKey.SignData(AddressSignedPart(idSig), HashAlgorithmName.SHA384)), 8);

                var check = RrnSignatureCheck.Check(IdentityData, idSig, AddressData, addrSig, Certificates(rrn, root));

                Assert.True(check.IdentityValid);
                Assert.True(check.AddressValid);
                Assert.Equal("ECDSA P-384 SHA384", check.Algorithm);
                Assert.True(check.ChainValid, check.ChainText);
            }
        }

        [Fact]
        public void Ecdsa_ChangedData_IsInvalid()
        {
            using (var rootKey = ECDsa.Create(ECCurve.NamedCurves.nistP384))
            using (var rrnKey = ECDsa.Create(ECCurve.NamedCurves.nistP384))
            using (var root = MakeRoot(rootKey))
            {
                var rrn = Issue(new CertificateRequest("CN=Test RRN", rrnKey, HashAlgorithmName.SHA384), root);
                var idSig = Pad(P1363ToDer(rrnKey.SignData(IdentityData, HashAlgorithmName.SHA384)), 8);
                var changed = (byte[]) IdentityData.Clone();
                changed[5] ^= 1;

                var check = RrnSignatureCheck.Check(changed, idSig, null, null, Certificates(rrn, root));
                Assert.False(check.IdentityValid);
                Assert.Null(check.AddressValid);
            }
        }

        [Fact]
        public void Chain_FromAnotherRoot_IsInvalid()
        {
            using (var rootKey = RSA.Create(2048))
            using (var otherKey = RSA.Create(2048))
            using (var rrnKey = RSA.Create(2048))
            using (var root = MakeRoot(rootKey))
            using (var otherRoot = MakeRoot(otherKey))
            {
                var rrn = Issue(new CertificateRequest("CN=Test RRN", rrnKey, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1), otherRoot);
                var idSig = rrnKey.SignData(IdentityData, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

                var check = RrnSignatureCheck.Check(IdentityData, idSig, null, null, Certificates(rrn, root));
                Assert.True(check.IdentityValid); // the signature itself matches the RRN key
                Assert.False(check.ChainValid, check.ChainText);
            }
        }

        [Fact]
        public void NoRrnCertificate_NothingIsChecked()
        {
            var check = RrnSignatureCheck.Check(IdentityData, new byte[256], AddressData, new byte[256], new EidCertificates());
            Assert.Null(check.IdentityValid);
            Assert.Null(check.AddressValid);
            Assert.Null(check.ChainValid);
        }
    }

    public class CertificateFileTests
    {
        [Fact]
        public void Parse_IgnoresTheZeroPadding()
        {
            using (var key = RSA.Create(2048))
            using (var certificate = new CertificateRequest("CN=Test", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1)
                       .CreateSelfSigned(DateTimeOffset.UtcNow, DateTimeOffset.UtcNow.AddYears(1)))
            {
                var file = Pad(certificate.RawData, 1100); // as written at personalisation
                Assert.Equal(certificate.RawData.Length, EidCertificates.DerLength(file));
                using (var parsed = EidCertificates.Parse(file))
                    Assert.Equal(certificate.Thumbprint, parsed.Thumbprint);
            }
        }

        [Fact]
        public void Parse_EmptyFile_IsNull()
        {
            Assert.Null(EidCertificates.Parse(new byte[2500]));
            Assert.Null(EidCertificates.Parse(null));
            Assert.Equal(0, EidCertificates.DerLength(new byte[] {0x30, 0x82, 0x10})); // header cut off
        }
    }
}
