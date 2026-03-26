using System.Text.RegularExpressions;

namespace phierma_homes.Helper
{
    public static class StringExtensions
    {
        public static string TruncateText(this string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            if (text.Length <= maxLength)
                return text;

            // Truncate without cutting in the middle of a word (optional)
            int lastSpace = text.LastIndexOf(' ', maxLength);
            if (lastSpace > 0)
                return text.Substring(0, lastSpace) + "...";

            return text.Substring(0, maxLength) + "...";
        }

        public static string StripHtml(this string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            return Regex.Replace(input, "<.*?>", string.Empty);
        }
    }
}
