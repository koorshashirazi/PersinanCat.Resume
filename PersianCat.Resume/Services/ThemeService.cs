namespace PersianCat.Resume.Services;

public enum Theme
{
    Dark,
    Light
}

/// <summary>
/// تم تاریک/روشن. تشخیص اولیه (localStorage یا prefers-color-scheme) قبل از بالا آمدن Blazor
/// در اسکریپت inline صفحه انجام شده است تا Flash رخ ندهد؛ این سرویس فقط وضعیت را می‌خواند و تغییر می‌دهد.
/// </summary>
public sealed class ThemeService(BrowserInterop browser)
{
    public Theme Current { get; private set; } = Theme.Dark;

    public event Action? Changed;

    public async Task InitializeAsync()
    {
        Current = Parse(await browser.GetThemeAsync());
    }

    public Task ToggleAsync() => SetAsync(Current == Theme.Dark ? Theme.Light : Theme.Dark);

    public async Task SetAsync(Theme theme)
    {
        Current = Parse(await browser.SetThemeAsync(theme == Theme.Light ? "light" : "dark"));
        Changed?.Invoke();
    }

    private static Theme Parse(string? value) =>
        string.Equals(value, "light", StringComparison.OrdinalIgnoreCase) ? Theme.Light : Theme.Dark;
}
