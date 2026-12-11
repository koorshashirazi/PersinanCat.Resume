using System.Globalization;

namespace PersianCat.Resume.Localization;

/// <summary>
/// .NET ارقام را همیشه لاتین چاپ می‌کند؛ برای فارسی ارقام به فارسی تبدیل می‌شوند.
/// </summary>
public static class CultureFormat
{
    private const string PersianDigits = "۰۱۲۳۴۵۶۷۸۹";

    public static string Digits(string value) => Digits(value, CultureInfo.CurrentCulture);

    public static string Digits(string value, CultureInfo culture)
    {
        if (culture.TwoLetterISOLanguageName != "fa" || string.IsNullOrEmpty(value))
        {
            return value;
        }

        return string.Create(value.Length, value, static (span, source) =>
        {
            for (var i = 0; i < source.Length; i++)
            {
                var c = source[i];
                span[i] = c is >= '0' and <= '9' ? PersianDigits[c - '0'] : c == '%' ? '٪' : c;
            }
        });
    }

    public static string Number(int value) => Digits(value.ToString(CultureInfo.InvariantCulture));

    public static string Percent(int value) => CultureInfo.CurrentCulture.Name switch
    {
        "de-DE" => $"{value} %",
        _ => Digits($"{value}%")
    };
}
