using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace YTDAkademi.Extensions
{
    public static partial class StringExtensions
    {
        public static string ToUrlSlug(this string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "icerik";
            }

            var text = value.Trim()
                .Replace("C#", "csharp", StringComparison.OrdinalIgnoreCase)
                .Replace(".NET", "dotnet", StringComparison.OrdinalIgnoreCase)
                .Replace("&", " ve ", StringComparison.Ordinal);

            text = ReplaceTurkishCharacters(text).ToLowerInvariant();
            text = RemoveDiacritics(text);
            text = InvalidSlugCharactersRegex().Replace(text, "-");
            text = DuplicateDashRegex().Replace(text, "-").Trim('-');

            return string.IsNullOrWhiteSpace(text) ? "icerik" : text;
        }

        private static string ReplaceTurkishCharacters(string value)
        {
            return value
                .Replace('ç', 'c')
                .Replace('Ç', 'c')
                .Replace('ğ', 'g')
                .Replace('Ğ', 'g')
                .Replace('ı', 'i')
                .Replace('I', 'i')
                .Replace('İ', 'i')
                .Replace('ö', 'o')
                .Replace('Ö', 'o')
                .Replace('ş', 's')
                .Replace('Ş', 's')
                .Replace('ü', 'u')
                .Replace('Ü', 'u');
        }

        private static string RemoveDiacritics(string value)
        {
            var normalized = value.Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder(normalized.Length);

            foreach (var character in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(character);
                }
            }

            return builder.ToString().Normalize(NormalizationForm.FormC);
        }

        [GeneratedRegex("[^a-z0-9]+", RegexOptions.Compiled)]
        private static partial Regex InvalidSlugCharactersRegex();

        [GeneratedRegex("-{2,}", RegexOptions.Compiled)]
        private static partial Regex DuplicateDashRegex();
    }
}
