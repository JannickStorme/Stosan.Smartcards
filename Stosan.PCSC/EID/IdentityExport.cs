using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Stosan.Smartcard.EID
{
    /// <summary>Writes an <see cref="Identity" /> as JSON or as a vCard, without extra libraries.</summary>
    public static class IdentityExport
    {
        /// <summary>
        ///     All fields of the identity and the address as JSON. Dates are ISO 8601 (yyyy-MM-dd), or null when the card
        ///     has no complete date. The photo is added as base64 when <paramref name="includePhoto" /> is set.
        /// </summary>
        public static string ToJson(Identity identity, bool includePhoto = false)
        {
            if (identity == null) throw new ArgumentNullException(nameof(identity));
            var json = new JsonWriter();
            json.Begin();
            json.Property("cardNumber", identity.CardNumber);
            json.Property("chipNumber", identity.ChipNumber);
            json.Property("validFrom", IsoDate(identity.ValidFrom));
            json.Property("validUntil", IsoDate(identity.ValidUntil));
            json.Property("issuingMunicipality", identity.Municipality);
            json.Property("documentType", identity.DocumentType);
            json.Property("documentTypeText", identity.DocumentTypeText);
            json.Property("nationalNumber", identity.NationalNumber);
            json.Property("surname", identity.Surname);
            json.Property("firstNames", identity.FirstName);
            json.Property("thirdFirstNameInitial", identity.ThirdFirstNameInitial);
            json.Property("nationality", identity.Nationality);
            json.Property("birthLocation", identity.BirthLocation);
            json.Property("dateOfBirth", IsoDate(identity.DateOfBirth));
            json.Property("birthDateOnCard", identity.BirthDate);
            json.Property("gender", identity.Gender);
            json.Property("nobleCondition", identity.NobleCondition);
            json.Property("specialStatus", identity.SpecialStatus);
            json.Property("specialStatusText", identity.SpecialStatusText);
            if (identity.Address == null)
            {
                json.Property("address", (string) null);
            }
            else
            {
                json.BeginObject("address");
                json.Property("street", identity.Address.Street);
                json.Property("zip", identity.Address.Zip);
                json.Property("municipality", identity.Address.Municipality);
                json.End();
            }
            json.Property("photoVerified", identity.PhotoVerified);
            json.Property("identitySignatureValid", identity.Signature?.IdentityValid);
            json.Property("addressSignatureValid", identity.Signature?.AddressValid);
            if (includePhoto)
                json.Property("photoJpegBase64", identity.Photo == null ? null : Convert.ToBase64String(identity.Photo));
            json.End();
            return json.ToString();
        }

        /// <summary>
        ///     A vCard 3.0 contact (name, birthday, home address and the photo when <paramref name="includePhoto" />
        ///     is set). The national number is left out: it does not belong in an address book.
        /// </summary>
        public static string ToVCard(Identity identity, bool includePhoto = true)
        {
            if (identity == null) throw new ArgumentNullException(nameof(identity));
            var lines = new List<string>
            {
                "BEGIN:VCARD",
                "VERSION:3.0",
                $"N:{Escape(identity.Surname)};{Escape(identity.FirstName)};;;",
                $"FN:{Escape($"{identity.FirstName} {identity.Surname}".Trim())}"
            };
            if (identity.DateOfBirth.HasValue)
                lines.Add($"BDAY:{IsoDate(identity.DateOfBirth)}");
            var address = identity.Address;
            if (address != null)
                lines.Add($"ADR;TYPE=HOME:;;{Escape(address.Street)};{Escape(address.Municipality)};;{Escape(address.Zip)};{Escape("Belgium")}");
            if (includePhoto && identity.Photo != null)
                lines.Add($"PHOTO;ENCODING=b;TYPE=JPEG:{Convert.ToBase64String(identity.Photo)}");
            lines.Add("END:VCARD");

            var result = new StringBuilder();
            foreach (var line in lines) Fold(result, line);
            return result.ToString();
        }

        private static string IsoDate(DateTime? date) =>
            date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        /// <summary>vCard text value: backslash, comma, semicolon and newlines are escaped.</summary>
        private static string Escape(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            return text.Replace("\\", "\\\\").Replace(",", "\\,").Replace(";", "\\;")
                .Replace("\r\n", "\\n").Replace("\n", "\\n");
        }

        /// <summary>vCard lines are at most 75 characters; longer ones go on with CRLF and a space.</summary>
        private static void Fold(StringBuilder result, string line)
        {
            const int max = 75;
            var first = true;
            var pos = 0;
            while (pos < line.Length)
            {
                var length = Math.Min(first ? max : max - 1, line.Length - pos);
                // Do not split a UTF-16 surrogate pair.
                if (pos + length < line.Length && char.IsHighSurrogate(line[pos + length - 1])) length--;
                if (!first) result.Append(' ');
                result.Append(line, pos, length).Append("\r\n");
                pos += length;
                first = false;
            }
        }

        /// <summary>Just enough JSON: objects with string, bool and null values, indented.</summary>
        private class JsonWriter
        {
            private readonly StringBuilder _Text = new StringBuilder();
            private readonly Stack<bool> _First = new Stack<bool>();

            public void Begin()
            {
                _Text.Append('{');
                _First.Push(true);
            }

            public void BeginObject(string name)
            {
                Name(name);
                Begin();
            }

            public void End()
            {
                _First.Pop();
                _Text.Append('\n').Append(' ', 2 * _First.Count).Append('}');
            }

            public void Property(string name, string value)
            {
                Name(name);
                if (value == null) _Text.Append("null");
                else Quote(value);
            }

            public void Property(string name, bool? value)
            {
                Name(name);
                _Text.Append(value == null ? "null" : value.Value ? "true" : "false");
            }

            private void Name(string name)
            {
                if (!_First.Pop()) _Text.Append(',');
                _First.Push(false);
                _Text.Append('\n').Append(' ', 2 * _First.Count);
                Quote(name);
                _Text.Append(": ");
            }

            private void Quote(string text)
            {
                _Text.Append('"');
                foreach (var c in text)
                {
                    switch (c)
                    {
                        case '"': _Text.Append("\\\""); break;
                        case '\\': _Text.Append("\\\\"); break;
                        case '\n': _Text.Append("\\n"); break;
                        case '\r': _Text.Append("\\r"); break;
                        case '\t': _Text.Append("\\t"); break;
                        default:
                            if (c < 0x20) _Text.Append("\\u").Append(((int) c).ToString("x4"));
                            else _Text.Append(c);
                            break;
                    }
                }
                _Text.Append('"');
            }

            public override string ToString() => _Text.ToString();
        }
    }
}
