namespace PersianCat.Resume.Services;

/// <summary>زمان ماندن در صفحه را به‌صورت رویداد engagement ثبت می‌کند.</summary>
public sealed class TimeOnPageTracker(IAnalyticsService analytics, TimeProvider timeProvider)
{
    private DateTimeOffset _enteredAt;
    private string? _currentPage;

    public async Task StartTrackingAsync(string pageName)
    {
        if (!string.IsNullOrEmpty(_currentPage))
        {
            await EndTrackingAsync();
        }

        _currentPage = pageName;
        _enteredAt = timeProvider.GetUtcNow();
    }

    public async Task EndTrackingAsync()
    {
        if (string.IsNullOrEmpty(_currentPage))
        {
            return;
        }

        var seconds = (int)(timeProvider.GetUtcNow() - _enteredAt).TotalSeconds;
        await analytics.TrackEventAsync("engagement", "time_on_page", _currentPage, seconds);
        _currentPage = null;
    }
}
