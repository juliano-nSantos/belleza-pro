namespace BellezaPro.Shared.Helpers
{
    public static class PhoneHelper
    {
        public static string OnlyNumbers(string? value)
            => string.IsNullOrWhiteSpace(value)
                ? string.Empty
                : new string(value.Where(char.IsDigit).ToArray());

        public static string SomenteNumeros(this string? value)
            => string.IsNullOrWhiteSpace(value)
                ? string.Empty
                : new string(value.Where(char.IsDigit).ToArray());
    }
}
