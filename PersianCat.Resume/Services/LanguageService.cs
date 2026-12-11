using System.Globalization;
using PersianCat.Resume.Localization;

namespace PersianCat.Resume.Services;

public sealed record SupportedLanguage(string Culture, string NativeName, string ShortName, bool IsRtl);

/// <summary>
/// مدیریت زبان: انتخاب اولیه (query ?l=، localStorage، زبان مرورگر)، ذخیره و تغییر بدون Reload.
/// </summary>
public sealed class LanguageService(BrowserInterop browser, JsonStringLocalizer localizer)
{
    public const string DefaultCulture = "en-US";

    // نام هر زبان به خط خودش نمایش داده می‌شود (الگوی رایج انتخاب‌گر زبان)
    public static readonly IReadOnlyList<SupportedLanguage> Supported =
    [
        new("en-US", "English", "EN", false),
        new("de-DE", "Deutsch", "DE", false),
        new("fa-IR", "فارسی", "FA", true)
    ];

    public SupportedLanguage Current { get; private set; } = Supported[0];

    public bool IsRtl => Current.IsRtl;

    /// <summary>بعد از بارگذاری رشته‌های زبان جدید رخ می‌دهد.</summary>
    public event Action? Changed;

    public async Task InitializeAsync()
    {
        var culture = await browser.GetStoredLanguageAsync();

        if (Find(culture) is null)
        {
            var browserLanguages = await browser.GetBrowserLanguagesAsync();
            culture = browserLanguages
                .Select(lang => Find(lang) ?? Supported.FirstOrDefault(s => s.Culture.StartsWith(lang.Split('-')[0] + "-", StringComparison.OrdinalIgnoreCase)))
                .FirstOrDefault(s => s is not null)?.Culture;
        }

        await ApplyAsync(Find(culture) ?? Supported[0], notify: false);
    }

    public async Task SetLanguageAsync(string culture)
    {
        var language = Find(culture) ?? Supported[0];
        if (language == Current && localizer.IsLoaded)
        {
            return;
        }

        await ApplyAsync(language, notify: true);
    }

    private async Task ApplyAsync(SupportedLanguage language, bool notify)
    {
        var cultureInfo = CultureInfo.GetCultureInfo(language.Culture);
        CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
        CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;
        CultureInfo.CurrentCulture = cultureInfo;
        CultureInfo.CurrentUICulture = cultureInfo;

        await localizer.LoadAsync(language.Culture);
        await browser.ApplyLanguageAsync(language.Culture);
        Current = language;

        if (notify)
        {
            Changed?.Invoke();
        }
    }

    private static SupportedLanguage? Find(string? culture) =>
        Supported.FirstOrDefault(s => string.Equals(s.Culture, culture, StringComparison.OrdinalIgnoreCase));
}
