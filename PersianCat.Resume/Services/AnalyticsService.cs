namespace PersianCat.Resume.Services;

public interface IAnalyticsService
{
    Task InitializeAsync();
    Task TrackPageViewAsync(string pagePath, string pageTitle);
    Task TrackEventAsync(string category, string action, string? label = null, int? value = null);
}

/// <summary>
/// Google Analytics 4. اسکریپت gtag به‌صورت async و بعد از idle بارگذاری می‌شود (js/site.js)،
/// پس هیچ‌وقت رندر را Block نمی‌کند. خطاهای Analytics هرگز به کاربر نمی‌رسد.
/// </summary>
public sealed class AnalyticsService(BrowserInterop browser, IConfiguration configuration, ILogger<AnalyticsService> logger)
    : IAnalyticsService
{
    private string? MeasurementId => configuration["Analytics:MeasurementId"];

    public async Task InitializeAsync()
    {
        if (string.IsNullOrWhiteSpace(MeasurementId))
        {
            return;
        }

        await SafeAsync(() => browser.InitAnalyticsAsync(MeasurementId), "init");
    }

    public Task TrackPageViewAsync(string pagePath, string pageTitle) =>
        SafeAsync(() => browser.TrackPageViewAsync(pagePath, pageTitle), pagePath);

    public Task TrackEventAsync(string category, string action, string? label = null, int? value = null) =>
        SafeAsync(() => browser.TrackEventAsync(action, new Dictionary<string, object?>
        {
            ["event_category"] = category,
            ["event_label"] = label,
            ["value"] = value
        }), $"{category}:{action}");

    private async Task SafeAsync(Func<ValueTask> action, string context)
    {
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            logger.LogDebug(ex, "Analytics call failed ({Context})", context);
        }
    }
}
