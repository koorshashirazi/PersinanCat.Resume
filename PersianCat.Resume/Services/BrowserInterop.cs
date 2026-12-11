using Microsoft.JSInterop;

namespace PersianCat.Resume.Services;

/// <summary>
/// تنها نقطه‌ی تماس C# با js/site.js. نام توابع JS فقط اینجا تکرار می‌شوند.
/// </summary>
public sealed class BrowserInterop(IJSRuntime js)
{
    public ValueTask<string> GetThemeAsync() => js.InvokeAsync<string>("resume.theme.get");

    public ValueTask<string> SetThemeAsync(string theme) => js.InvokeAsync<string>("resume.theme.set", theme);

    public ValueTask<string?> GetStoredLanguageAsync() => js.InvokeAsync<string?>("resume.language.getStored");

    public ValueTask<string[]> GetBrowserLanguagesAsync() => js.InvokeAsync<string[]>("resume.language.getBrowserLanguages");

    public ValueTask ApplyLanguageAsync(string culture) => js.InvokeVoidAsync("resume.language.apply", culture);

    public ValueTask InitScrollSpyAsync<T>(DotNetObjectReference<T> reference, IEnumerable<string> sectionIds) where T : class
        => js.InvokeVoidAsync("resume.scrollSpy.init", reference, sectionIds);

    public ValueTask DisposeScrollSpyAsync() => js.InvokeVoidAsync("resume.scrollSpy.dispose");

    public ValueTask InitAnalyticsAsync(string measurementId) => js.InvokeVoidAsync("resume.analytics.init", measurementId);

    public ValueTask TrackEventAsync(string name, IDictionary<string, object?> parameters)
        => js.InvokeVoidAsync("resume.analytics.event", name, parameters);

    public ValueTask TrackPageViewAsync(string path, string title) => js.InvokeVoidAsync("resume.analytics.pageView", path, title);

    public ValueTask ScrollToTopAsync() => js.InvokeVoidAsync("resume.ui.scrollToTop");

    public ValueTask ScrollToIdAsync(string id) => js.InvokeVoidAsync("resume.ui.scrollToId", id);

    public ValueTask OpenUrlAsync(string url) => js.InvokeVoidAsync("resume.ui.openUrl", url);

    public ValueTask PrintAsync() => js.InvokeVoidAsync("resume.ui.print");
}
