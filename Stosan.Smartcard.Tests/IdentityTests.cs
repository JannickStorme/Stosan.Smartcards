using System;
using System.Security.Cryptography;
using Stosan.Smartcard.EID;
using Xunit;
using static Stosan.Smartcard.Tests.TestData;

namespace Stosan.Smartcard.Tests
{
    public class IdentityTests
    {
        [Fact]
        public void Parse_ReadsAllFields()
        {
            var identity = Identity.Parse(IdentityFile());

            Assert.Equal("592000000012", identity.CardNumber);
            Assert.Equal("534C494E", identity.ChipNumber);
            Assert.Equal("01.02.2020", identity.ValidityDateBegin);
            Assert.Equal("01.02.2030", identity.ValidityDateEnd);
            Assert.Equal("Testgemeente", identity.Municipality);
            Assert.Equal("90052400000", identity.NationalNumber);
            Assert.Equal("Voorbeeld", identity.Surname);
            Assert.Equal("Jan Piet", identity.FirstName);
            Assert.Equal("K", identity.ThirdFirstNameInitial);
            Assert.Equal("Belg", identity.Nationality);
            Assert.Equal("Testplaats", identity.BirthLocation);
            Assert.Equal("24.05.1990", identity.BirthDate);
            Assert.Equal("M", identity.Gender);
            Assert.Equal("", identity.NobleCondition);
            Assert.Equal("eID (Belgian citizen) (1)", identity.DocumentTypeText);
            Assert.Equal("No status", identity.SpecialStatusText);
            Assert.Equal(32, identity.PhotoHash.Length);
        }

        [Fact]
        public void Parse_KeepsUtf8Characters()
        {
            var identity = Identity.Parse(Tlv((0x07, Utf8("Dupré-Müller")), (0x0A, Utf8("Française")), (0x0B, Utf8("Liège"))));
            Assert.Equal("Dupré-Müller", identity.Surname);
            Assert.Equal("Française", identity.Nationality);
            Assert.Equal("Liège", identity.BirthLocation);
        }

        [Theory]
        [InlineData("24 MEI 1990", "24.05.1990")] // Dutch
        [InlineData("01 MAAR 1975", "01.03.1975")]
        [InlineData("15 OKT 2001", "15.10.2001")]
        [InlineData("24 MAI 1990", "24.05.1990")] // French
        [InlineData("01 MARS 1975", "01.03.1975")]
        [InlineData("03 AOUT 1960", "03.08.1960")]
        [InlineData("09 FEV 1999", "09.02.1999")]
        [InlineData("01.MÄR.1975", "01.03.1975")] // German
        [InlineData("31.DEZ.1980", "31.12.1980")]
        [InlineData("7 JAN 2010", "07.01.2010")]
        public void BirthDate_IsNormalised(string onCard, string expected)
        {
            Assert.Equal(expected, Identity.NormalizeBirthDate(onCard));
        }

        [Theory]
        [InlineData("1975")] // year only
        [InlineData("00 XYZ 1975")] // unknown month
        [InlineData("")]
        public void BirthDate_StaysAsItIs_WhenNotADate(string onCard)
        {
            Assert.Equal(onCard, Identity.NormalizeBirthDate(onCard));
        }

        [Fact]
        public void Dates_AreParsed()
        {
            var identity = Identity.Parse(IdentityFile("01.MÄR.1975", "05.06.2021", "05.06.2031"));
            Assert.Equal(new DateTime(1975, 3, 1), identity.DateOfBirth);
            Assert.Equal(new DateTime(2021, 6, 5), identity.ValidFrom);
            Assert.Equal(new DateTime(2031, 6, 5), identity.ValidUntil);
        }

        [Fact]
        public void Dates_AreNull_WhenNotADate()
        {
            var identity = Identity.Parse(IdentityFile("1975", "??", ""));
            Assert.Null(identity.DateOfBirth);
            Assert.Null(identity.ValidFrom);
            Assert.Null(identity.ValidUntil);
            Assert.False(identity.IsExpired);
        }

        [Fact]
        public void IsExpiredOn_CardIsValidThroughItsLastDay()
        {
            var identity = Identity.Parse(IdentityFile(validUntil: "15.04.2030"));
            Assert.False(identity.IsExpiredOn(new DateTime(2030, 4, 14)));
            Assert.False(identity.IsExpiredOn(new DateTime(2030, 4, 15, 23, 59, 0)));
            Assert.True(identity.IsExpiredOn(new DateTime(2030, 4, 16)));
        }

        [Fact]
        public void CheckPhoto_ComparesWithTheHashOfItsLength()
        {
            var photo = Utf8("not really a JPEG");
            using (var sha1 = SHA1.Create())
            using (var sha256 = SHA256.Create())
            using (var sha384 = SHA384.Create())
            {
                Assert.True(Identity.CheckPhoto(photo, sha1.ComputeHash(photo)));
                Assert.True(Identity.CheckPhoto(photo, sha256.ComputeHash(photo)));
                Assert.True(Identity.CheckPhoto(photo, sha384.ComputeHash(photo)));

                var wrong = sha256.ComputeHash(photo);
                wrong[0] ^= 1;
                Assert.False(Identity.CheckPhoto(photo, wrong));
            }
        }

        [Fact]
        public void CheckPhoto_IsNull_WhenNothingToCompare()
        {
            Assert.Null(Identity.CheckPhoto(null, new byte[32]));
            Assert.Null(Identity.CheckPhoto(new byte[10], null));
            Assert.Null(Identity.CheckPhoto(new byte[10], new byte[16])); // unknown hash length
        }

#pragma warning disable CS0618 // the old name is tested on purpose
        [Fact]
        public void Addres_StillWorks_ForOldCode()
        {
            var identity = Identity.Parse(IdentityFile());
            identity.Address = Address.Parse(Tlv((0x01, Utf8("Straat 1"))));
            Assert.Same(identity.Address, identity.Addres);
        }
#pragma warning restore CS0618
    }
}
