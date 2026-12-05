using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Stosan.Smartcard.EID;
using Xunit;
using static Stosan.Smartcard.Tests.TestData;

namespace Stosan.Smartcard.Tests
{
    public class ExportTests
    {
        private static Identity MakeIdentity(byte[] photo = null)
        {
            var identity = Identity.Parse(IdentityFile("01.MÄR.1975"));
            identity.Address = Address.Parse(Tlv((0x01, Utf8("Straat \"De Hoek\" 1; bus 2, achter")), (0x02, Utf8("9999")),
                (0x03, Utf8("Sint-Testens"))));
            identity.Photo = photo;
            return identity;
        }

        [Fact]
        public void Json_HasTheFieldsWithIsoDates()
        {
            var json = IdentityExport.ToJson(MakeIdentity());
            Assert.Contains("\"surname\": \"Voorbeeld\"", json);
            Assert.Contains("\"dateOfBirth\": \"1975-03-01\"", json);
            Assert.Contains("\"validUntil\": \"2030-02-01\"", json);
            Assert.Contains("\"street\": \"Straat \\\"De Hoek\\\" 1; bus 2, achter\"", json);
            Assert.Contains("\"photoVerified\": null", json);
            Assert.DoesNotContain("photoJpegBase64", json);
        }

        [Fact]
        public void Json_IsValidJson()
        {
            var json = IdentityExport.ToJson(MakeIdentity(new byte[] {1, 2, 3}), includePhoto: true);
            Assert.StartsWith("{", json);
            Assert.EndsWith("}", json);
#if NET
            using (var document = System.Text.Json.JsonDocument.Parse(json))
            {
                var root = document.RootElement;
                Assert.Equal("Jan Piet", root.GetProperty("firstNames").GetString());
                Assert.Equal("9999", root.GetProperty("address").GetProperty("zip").GetString());
                Assert.Equal("AQID", root.GetProperty("photoJpegBase64").GetString());
                Assert.Equal(System.Text.Json.JsonValueKind.Null, root.GetProperty("identitySignatureValid").ValueKind);
            }
#endif
        }

        [Fact]
        public void Json_WithoutAddressOrDates()
        {
            var identity = Identity.Parse(IdentityFile("1975", "", ""));
            var json = IdentityExport.ToJson(identity);
            Assert.Contains("\"address\": null", json);
            Assert.Contains("\"dateOfBirth\": null", json);
            Assert.Contains("\"birthDateOnCard\": \"1975\"", json);
        }

        [Fact]
        public void VCard_HasNameBirthdayAndEscapedAddress()
        {
            var vcard = IdentityExport.ToVCard(MakeIdentity());
            // Long lines are folded (CRLF + space): unfold them first.
            var lines = vcard.Replace("\r\n ", "").Split(new[] {"\r\n"}, StringSplitOptions.None);
            Assert.Equal("BEGIN:VCARD", lines[0]);
            Assert.Equal("VERSION:3.0", lines[1]);
            Assert.Contains("N:Voorbeeld;Jan Piet;;;", lines);
            Assert.Contains("FN:Jan Piet Voorbeeld", lines);
            Assert.Contains("BDAY:1975-03-01", lines);
            Assert.Contains("ADR;TYPE=HOME:;;Straat \"De Hoek\" 1\\; bus 2\\, achter;Sint-Testens;;9999;Belgium", lines);
            Assert.Equal("END:VCARD", lines[lines.Length - 2]);
            Assert.Equal("", lines[lines.Length - 1]); // ends with CRLF
            Assert.DoesNotContain("90052400000", vcard); // no national number
        }

        [Fact]
        public void VCard_FoldsLongLines()
        {
            var photo = Enumerable.Range(0, 3000).Select(i => (byte) i).ToArray();
            var vcard = IdentityExport.ToVCard(MakeIdentity(photo));
            var lines = vcard.Split(new[] {"\r\n"}, StringSplitOptions.None);
            Assert.All(lines, line => Assert.True(line.Length <= 75, $"line of {line.Length}"));

            // Unfolding (remove CRLF + space) gives the photo back.
            var unfolded = vcard.Replace("\r\n ", "");
            var photoLine = unfolded.Split(new[] {"\r\n"}, StringSplitOptions.None).Single(l => l.StartsWith("PHOTO"));
            Assert.Equal(photo, Convert.FromBase64String(photoLine.Substring(photoLine.IndexOf(':') + 1)));
        }

        [Fact]
        public void VCard_WithoutPhoto_WhenAskedSo()
        {
            var vcard = IdentityExport.ToVCard(MakeIdentity(new byte[] {1, 2, 3}), includePhoto: false);
            Assert.DoesNotContain("PHOTO", vcard);
        }
    }

    public class AsyncTests
    {
        [Fact]
        public async Task ReadIdentityAsync_Cancelled_DoesNotTouchTheReader()
        {
            var reader = new EidReader("no such reader");
            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => reader.ReadIdentityAsync(true, new CancellationToken(true)));
            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => reader.ReadCertificatesAsync(new CancellationToken(true)));
        }
    }
}
