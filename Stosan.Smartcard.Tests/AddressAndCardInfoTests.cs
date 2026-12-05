using System;
using System.Linq;
using Stosan.Smartcard.EID;
using Xunit;
using static Stosan.Smartcard.Tests.TestData;

namespace Stosan.Smartcard.Tests
{
    public class AddressTests
    {
        [Fact]
        public void Parse_ReadsStreetZipAndMunicipality()
        {
            var address = Address.Parse(Tlv((0x01, Utf8("Voorbeeldstraat 12 bus 3")), (0x02, Utf8("9999")),
                (0x03, Utf8("Sint-Testens-Lennik"))));
            Assert.Equal("Voorbeeldstraat 12 bus 3", address.Street);
            Assert.Equal("9999", address.Zip);
            Assert.Equal("Sint-Testens-Lennik", address.Municipality);
            Assert.Empty(address.EmptyFields());
        }

        [Fact]
        public void Parse_StopsAtTheZeroPadding()
        {
            // The address file is longer than its content: zero bytes follow.
            var address = Address.Parse(Pad(Tlv((0x01, Utf8("Rue de l'Essai 5")), (0x02, Utf8("1000")), (0x03, Utf8("Bruxelles"))), 40));
            Assert.Equal("Bruxelles", address.Municipality);
        }

        [Fact]
        public void EmptyFields_NamesWhatIsMissing()
        {
            var address = Address.Parse(Tlv((0x02, Utf8("1000"))));
            Assert.Equal(new[] {"Street", "Municipality"}, address.EmptyFields().ToArray());
        }
    }

    public class CardInfoTests
    {
        private static byte[] CardData(byte applet, byte lifeCycle)
        {
            var data = new byte[CardInfo.Length];
            for (var i = 0; i < 16; i++) data[i] = (byte) (0xA0 + i); // serial number
            data[16] = 0xF3; // component code
            data[17] = 0x36; // OS number
            data[18] = 0x01; // OS version
            data[19] = 0x25; // softmask number
            data[20] = 0x01; // softmask version
            data[21] = applet;
            data[22] = 0x00;
            data[23] = 0x03; // global OS version 0x0003
            data[24] = 0x00;
            data[25] = 0x21;
            data[26] = 0x01;
            data[27] = lifeCycle;
            return data;
        }

        [Fact]
        public void Parse_ReadsTheFields()
        {
            var info = CardInfo.Parse(CardData(0x17, 0x0F));
            Assert.Equal("A0A1A2A3A4A5A6A7A8A9AAABACADAEAF", info.SerialNumber);
            Assert.Equal(0xF3, info.ComponentCode);
            Assert.Equal(0x17, info.AppletVersion);
            Assert.Equal("1.7", info.AppletVersionText);
            Assert.Equal(0x0003, info.GlobalOsVersion);
            Assert.Equal(0x21, info.Pkcs1Support);
        }

        [Theory]
        [InlineData(0x17, 0x0F, "Personalised")]
        [InlineData(0x18, 0x07, "Selectable (not personalised)")]
        [InlineData(0x11, 0x8A, "Activated")]
        [InlineData(0x11, 0x0F, "Deactivated")]
        [InlineData(0x11, 0xFF, "Locked")]
        public void LifeCycleText_DependsOnTheAppletVersion(byte applet, byte lifeCycle, string expected)
        {
            Assert.StartsWith(expected, CardInfo.Parse(CardData(applet, lifeCycle)).LifeCycleText);
        }

        [Fact]
        public void TraceString_LeavesOutTheSerialNumber()
        {
            var info = CardInfo.Parse(CardData(0x17, 0x0F));
            Assert.DoesNotContain(info.SerialNumber, info.ToTraceString());
        }

        [Fact]
        public void Parse_RefusesShortData()
        {
            Assert.Throws<ArgumentException>(() => CardInfo.Parse(new byte[10]));
        }
    }
}
