using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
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
            ThirdFirstNameInitial = string.Empty;
            NobleCondition = string.Empty;
            DocumentType = string.Empty;
            SpecialStatus = string.Empty;
        }

        public string CardNumber { get; private set; }

        public string ChipNumber { get; private set; }

        public string ValidityDateBegin { get; private set; }

        public string ValidityDateEnd { get; private set; }

        /// <summary>First day the card is valid (<see cref="ValidityDateBegin" /> as a date), or null when unreadable.</summary>
        public DateTime? ValidFrom => ParseCardDate(ValidityDateBegin);

        /// <summary>Last day the card is valid (<see cref="ValidityDateEnd" /> as a date), or null when unreadable.</summary>
        public DateTime? ValidUntil => ParseCardDate(ValidityDateEnd);

        /// <summary>True when the last day of validity has passed.</summary>
        public bool IsExpired => IsExpiredOn(DateTime.Today);

        /// <summary>True when the card is no longer valid on <paramref name="date" /> (it is valid through <see cref="ValidUntil" />).</summary>
        public bool IsExpiredOn(DateTime date) => ValidUntil.HasValue && date.Date > ValidUntil.Value;

        public string Municipality { get; private set; }

        public string NationalNumber { get; private set; }

        public string Surname { get; private set; }

        public string FirstName { get; private set; }

        public string Nationality { get; private set; }

        public string BirthLocation { get; private set; }

        /// <summary>Birth date as DD.MM.YYYY; as on the card when the month name is unknown.</summary>
        public string BirthDate { get; private set; }

        /// <summary><see cref="BirthDate" /> as a date, or null when it is not a complete date.</summary>
        public DateTime? DateOfBirth => ParseCardDate(BirthDate);

        public string Gender { get; private set; }

        /// <summary>First letter of the third given name (tag 09).</summary>
        public string ThirdFirstNameInitial { get; private set; }

        /// <summary>Noble condition (tag 0E), empty for most people.</summary>
        public string NobleCondition { get; private set; }

        /// <summary>Document type code (tag 0F), e.g. "1" = eID; see <see cref="DocumentTypeText" />.</summary>
        public string DocumentType { get; private set; }

        /// <summary>Special status code (tag 10), e.g. "0" = no status; see <see cref="SpecialStatusText" />.</summary>
        public string SpecialStatus { get; private set; }

        /// <summary>
        ///     Hash of the photo file (tag 11): SHA-256 (32 bytes) on applet 1.7 cards, SHA-384 (48 bytes) on applet 1.8 cards, SHA-1 (20 bytes) on the oldest ones.
        /// </summary>
        public byte[] PhotoHash { get; private set; }

        /// <summary>
        ///     True when the photo matches <see cref="PhotoHash" />, false when it does not,
        ///     null when there is no photo or no hash to compare.
        /// </summary>
        public bool? PhotoVerified { get; internal set; }

        /// <summary>Applet version, life cycle and so on, from the GET CARD DATA command.</summary>
        public CardInfo Card { get; internal set; }

        /// <summary>The check of the National Register's signatures on the identity and address files (null: not read).</summary>
        public RrnSignatureCheck Signature { get; internal set; }

        /// <summary>Meaning of <see cref="DocumentType" />, from "ID and Address file contents" v5.0 (2023).</summary>
        public string DocumentTypeText
        {
            get
            {
                if (!int.TryParse(DocumentType, out var code)) return DocumentType;
                return DocumentTypes.TryGetValue(code, out var text) ? $"{text} ({code})" : $"unknown ({code})";
            }
        }

        /// <summary>Meaning of <see cref="SpecialStatus" />.</summary>
        public string SpecialStatusText
        {
            get
            {
                switch (SpecialStatus)
                {
                    case "": return string.Empty;
                    case "0": return "No status";
                    case "1": return "White cane (blind people)";
                    case "2": return "Extended minority";
                    case "3": return "White cane + extended minority";
                    case "4": return "Yellow cane (partially sighted people)";
                    case "5": return "Yellow cane + extended minority";
                    default: return $"unknown ({SpecialStatus})";
                }
            }
        }

        private static readonly Dictionary<int, string> DocumentTypes = new Dictionary<int, string>
        {
            {1, "eID (Belgian citizen)"}, {6, "Kids ID (< 12 years)"}, {7, "Bootstrap card"},
            {8, "Habilitation/machtigings card"}, {11, "A-card"}, {12, "B-card"}, {13, "C-card"},
            {14, "D-card"}, {15, "E-card"}, {16, "E+-card"}, {17, "F-card"}, {18, "F+-card"},
            {19, "H-card"}, {20, "I-card"}, {21, "J-card"}, {22, "M-card"}, {23, "N-card"},
            {27, "K-card"}, {28, "L-card"}, {31, "EU-card"}, {32, "EU+-card"}, {33, "A-card"},
            {34, "B-card"}, {35, "F-card"}, {36, "F+-card"},
            {61, "Kids foreigner card EU"}, {62, "Kids foreigner card EU+"}, {63, "Kids foreigner card A"},
            {64, "Kids foreigner card B"}, {65, "Kids foreigner card K"}, {66, "Kids foreigner card L"},
            {67, "Kids foreigner card F"}, {68, "Kids foreigner card F+"}, {69, "Kids foreigner card M"}
        };

        /// <summary>Compares the photo with the hash in the identity file (SHA-1, SHA-256 or SHA-384, by length).</summary>
        internal static bool? CheckPhoto(byte[] photo, byte[] expectedHash)
        {
            if (photo == null || expectedHash == null || expectedHash.Length == 0) return null;
            byte[] actual;
            switch (expectedHash.Length)
            {
                case 20: actual = Compat.Hash(HashAlgorithmName.SHA1, photo); break;
                case 32: actual = Compat.Hash(HashAlgorithmName.SHA256, photo); break;
                case 48: actual = Compat.Hash(HashAlgorithmName.SHA384, photo); break;
                default: return null;
            }
            return Compat.FixedTimeEquals(actual, expectedHash);
        }

        public Address Address { get; internal set; }

        /// <summary>Old name with a typo, kept so existing code keeps working.</summary>
        [Obsolete("Use Address")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public Address Addres => Address;

        public byte[] Photo { get; internal set; }

        internal static Identity Parse(byte[] data)
        {
            var identity = new Identity();
            var tagsSeen = new List<string>(); // tag(length), for the trace
            using (var memoryStream = new MemoryStream(data))
            {
                using (var binaryReader = new BinaryReader(memoryStream))
                {
                    // Read every tag up to the end of the file (it used to stop after tag 0D).
                    var id = binaryReader.ReadByte();
                    while (binaryReader.BaseStream.Position < data.Length)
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
                                identity.ThirdFirstNameInitial = Encoding.UTF8.GetString(bytes);
                                break;
                            case 0x0A:
                                // UTF-8: a nationality can have accents, e.g. "Française".
                                identity.Nationality = Encoding.UTF8.GetString(bytes);
                                break;
                            case 0x0B:
                                identity.BirthLocation = Encoding.UTF8.GetString(bytes);
                                break;
                            case 0x0C:
                                // UTF-8: the German month March is "MÄR".
                                identity.BirthDate = NormalizeBirthDate(Encoding.UTF8.GetString(bytes));
                                break;
                            case 0x0D:
                                identity.Gender = Encoding.ASCII.GetString(bytes);
                                break;
                            case 0x0E:
                                identity.NobleCondition = Encoding.UTF8.GetString(bytes);
                                break;
                            case 0x0F:
                                identity.DocumentType = Encoding.ASCII.GetString(bytes).Trim();
                                break;
                            case 0x10:
                                identity.SpecialStatus = Encoding.ASCII.GetString(bytes).Trim();
                                break;
                            case 0x11:
                                identity.PhotoHash = bytes;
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

        /// <summary>Parses DD.MM.YYYY, the format of the validity dates and of <see cref="BirthDate" />.</summary>
        internal static DateTime? ParseCardDate(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            return DateTime.TryParseExact(text.Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
                ? date
                : (DateTime?) null;
        }

        /// <summary>
        ///     The card has "DD mmmm YYYY" (Dutch and French cards) or "DD.mmm.YYYY" (German cards), with the month in
        ///     the language of the card ("ID and Address file contents" v5.0). Returns DD.MM.YYYY, or the text as it
        ///     is when the month is unknown.
        /// </summary>
        internal static string NormalizeBirthDate(string date)
        {
            if (date == null) return string.Empty;
            date = date.Trim();
            var parts = date.Split(new[] {' ', '.'}, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 3) return date;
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
            if (!translation.TryGetValue(parts[1].ToUpperInvariant(), out var month)) return date;
            return $"{parts[0].PadLeft(2, '0')}.{month:00}.{parts[2]}";
        }
    }
}