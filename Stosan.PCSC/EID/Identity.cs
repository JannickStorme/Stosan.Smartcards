using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Stosan.Smartcard.EID
{
    public class Identity
    {
        private Identity()
        {
            CardNumber = string.Empty;
            ChipNumber = string.Empty;
            ValidityDateBegin = string.Empty;
            ValidityDateEnd = string.Empty;
            Municipality = string.Empty;
            NationalNumber = string.Empty;
            Surname = string.Empty;
            FirstName = string.Empty;
            Nationality = string.Empty;
            BirthLocation = string.Empty;
            BirthDate = string.Empty;
            Gender = string.Empty;
        }

        public string CardNumber { get; private set; }

        public string ChipNumber { get; private set; }

        public string ValidityDateBegin { get; private set; }

        public string ValidityDateEnd { get; private set; }

        public string Municipality { get; private set; }

        public string NationalNumber { get; private set; }

        public string Surname { get; private set; }

        public string FirstName { get; private set; }

        public string Nationality { get; private set; }

        public string BirthLocation { get; private set; }

        public string BirthDate { get; private set; }

        public string Gender { get; private set; }

        public Address Addres { get; internal set; }

        public byte[] Photo { get; internal set; }

        internal static Identity Parse(byte[] data)
        {
            var identity = new Identity();
            var tagsSeen = new List<string>(); // tag(length), for the trace
            using (var memoryStream = new MemoryStream(data))
            {
                using (var binaryReader = new BinaryReader(memoryStream))
                {
                    var id = binaryReader.ReadByte();
                    var done = false;
                    while (!done && binaryReader.BaseStream.Position < data.Length)
                    {
                        var length = binaryReader.ReadByte();
                        var bytes = binaryReader.ReadBytes(length);
                        tagsSeen.Add($"{id:X2}({length})");
                        switch (id)
                        {
                            case 0x01:
                                identity.CardNumber = Encoding.ASCII.GetString(bytes);
                                break;
                            case 0x02:
                                var chipNumber = new StringBuilder();
                                foreach (var bt in bytes) chipNumber.Append(bt.ToString("X2"));
                                identity.ChipNumber = chipNumber.ToString();
                                break;
                            case 0x03:
                                identity.ValidityDateBegin = Encoding.ASCII.GetString(bytes);
                                break;
                            case 0x04:
                                identity.ValidityDateEnd = Encoding.ASCII.GetString(bytes);
                                break;
                            case 0x05:
                                identity.Municipality = Encoding.UTF8.GetString(bytes);
                                break;
                            case 0x06:
                                identity.NationalNumber = Encoding.ASCII.GetString(bytes);
                                break;
                            case 0x07:
                                identity.Surname = Encoding.UTF8.GetString(bytes);
                                break;
                            case 0x08:
                                identity.FirstName = Encoding.UTF8.GetString(bytes);
                                break;
                            case 0x09:
                                break;
                            case 0x0A:
                                identity.Nationality = Encoding.ASCII.GetString(bytes);
                                break;
                            case 0x0B:
                                identity.BirthLocation = Encoding.UTF8.GetString(bytes);
                                break;
                            case 0x0C:
                                identity.BirthDate = TranslateBirthDate(Encoding.ASCII.GetString(bytes));
                                break;
                            case 0x0D:
                                identity.Gender = Encoding.ASCII.GetString(bytes);
                                done = true;
                                break;
                        }

                        if (binaryReader.BaseStream.Position >= data.Length)
                            break;
                        id = binaryReader.ReadByte();
                    }
                }
            }

            SmartcardTrace.Write($"EID: identity file {data.Length} bytes, tags read: {string.Join(" ", tagsSeen)}");
            return identity;
        }

        /// <summary>Names of the fields that stayed empty (for the trace; the values themselves are not logged).</summary>
        internal IEnumerable<string> EmptyFields()
        {
            var fields = new Dictionary<string, string>
            {
                {nameof(CardNumber), CardNumber}, {nameof(ChipNumber), ChipNumber},
                {nameof(ValidityDateBegin), ValidityDateBegin}, {nameof(ValidityDateEnd), ValidityDateEnd},
                {nameof(Municipality), Municipality}, {nameof(NationalNumber), NationalNumber},
                {nameof(Surname), Surname}, {nameof(FirstName), FirstName}, {nameof(Nationality), Nationality},
                {nameof(BirthLocation), BirthLocation}, {nameof(BirthDate), BirthDate}, {nameof(Gender), Gender}
            };
            return fields.Where(f => string.IsNullOrEmpty(f.Value)).Select(f => f.Key);
        }

        public override string ToString()
        {
            return $"{Surname} {FirstName} ({Gender}) {Nationality},  Born in {BirthLocation} on {BirthDate}";
        }

        private static string TranslateBirthDate(string date)
        {
            var parts = date.Split(' ').Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
            if (parts.Count() != 3) return date;
            var translation = new Dictionary<string, int>
            {
                {"JAN", 1},
                {"FEB", 2},
                {"MAAR", 3},
                {"APR", 4},
                {"MEI", 5},
                {"JUN", 6},
                {"JUL", 7},
                {"AUG", 8},
                {"SEP", 9},
                {"OKT", 10},
                {"NOV", 11},
                {"DEC", 12},
                {"FEV", 2},
                {"MARS", 3},
                {"AVR", 4},
                {"MAI", 5},
                {"JUIN", 6},
                {"JUIL", 7},
                {"AOUT", 8},
                {"SEPT", 9},
                {"OCT", 10},
                {"MÄR", 3},
                {"DEZ", 12}
            };
            if (!translation.TryGetValue(parts[1], out var month)) return date;
            var result = $"{parts[0]}.{month.ToString().PadLeft(2, '0')}.{parts[2]}";
            return result;
        }
    }
}