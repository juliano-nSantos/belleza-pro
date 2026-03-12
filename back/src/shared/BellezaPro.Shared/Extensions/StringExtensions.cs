using System.Globalization;
using System.Text.RegularExpressions;
using System.Text;

namespace BellezaPro.Shared.Extensions
{
    public static class StringExtensions
    {
        public static string RemoveDotsDashBars(this string value)
        {
            var newValue = string.Empty;

            if (!string.IsNullOrEmpty(value))
                newValue = value.Replace(".", "").Replace("/", "").Replace("-", "");

            return newValue;
        }

        public static string RemoveDashParentheses(this string value)
        {
            var newValue = string.Empty;

            if (!string.IsNullOrEmpty(value))
                newValue = value.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "").Replace("+", "");

            return newValue;
        }

        public static string RemoveSpecialChars(this string text)
        {
            Regex regex = new Regex("(?:[^a-z0-9 ]|(?<=['\"])s)",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
            return regex.Replace(text, String.Empty).Replace(" ", string.Empty);
        }

        public static bool NotIsNullOrEmpty(this string value)
        {
            if (!string.IsNullOrEmpty(value))
                return true;

            return false;
        }

        public static bool IsNullOrEmpty(this string value)
        {
            if (string.IsNullOrEmpty(value))
                return true;

            return false;
        }

        public static bool IsNull(this string? value)
        {
            if (string.IsNullOrEmpty(value))
                return true;

            return false;
        }

        public static string RemoveAccents(this string value)
        {
            StringBuilder sbReturn = new();
            var arrayText = value.Normalize(NormalizationForm.FormD).ToCharArray();
            foreach (char letter in arrayText)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(letter) != UnicodeCategory.NonSpacingMark)
                    sbReturn.Append(letter);
            }

            return sbReturn.ToString();
        }
    }
}
