using System.Net.Http.Json;
using PersianCat.Resume.Models;

namespace PersianCat.Resume.Services;

/// <summary>
/// داده‌ی ساخت‌یافته‌ی رزومه را یک بار از data/resume.json می‌خواند و نگه می‌دارد.
/// </summary>
public sealed class ResumeDataService(HttpClient http, ILogger<ResumeDataService> logger)
{
    private Task<ResumeData?>? _loading;

    public Task<ResumeData?> GetAsync() => _loading ??= LoadAsync();

    private async Task<ResumeData?> LoadAsync()
    {
        try
        {
            return await http.GetFromJsonAsync("data/resume.json", ResumeJsonContext.Default.ResumeData);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Loading resume data failed");
            _loading = null; // تلاش دوباره در فراخوانی بعدی
            return null;
        }
    }
}
