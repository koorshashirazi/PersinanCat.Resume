using System.Globalization;
using System.Net.Http.Json;
using Microsoft.Extensions.Localization;
using PersianCat.Resume.Models;

namespace PersianCat.Resume.Localization;

/// <summary>
/// Localizer مبتنی بر JSON: رشته‌های هر زبان از wwwroot/Resources/{culture}.json خوانده می‌شوند.
/// اگر کلیدی پیدا نشود، خود کلید برگردانده می‌شود تا کمبود ترجمه در UI دیده شود.
/// </summary>
public sealed class JsonStringLocalizer(HttpClient httpClient, ILogger<JsonStringLocalizer> logger) : IStringLocalizer
{
    private readonly Dictionary<string, Dictionary<string, string>> _cache = new(StringComparer.OrdinalIgnoreCase);
    private Dictionary<string, string> _current = [];

    public bool IsLoaded => _current.Count > 0;

    public LocalizedString this[string name]
    {
        get
        {
            var found = _current.TryGetValue(name, out var value);
            return new LocalizedString(name, found ? value! : name, resourceNotFound: !found);
        }
    }

    public LocalizedString this[string name, params object[] arguments]
    {
        get
        {
            var value = this[name];
            return value.ResourceNotFound
                ? value
                : new LocalizedString(name, string.Format(CultureInfo.CurrentCulture, value.Value, arguments), false);
        }
    }

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) =>
        _current.Select(x => new LocalizedString(x.Key, x.Value, false));

    /// <summary>رشته‌های یک زبان را (با Cache) بارگذاری و فعال می‌کند.</summary>
    public async Task LoadAsync(string culture)
    {
        if (!_cache.TryGetValue(culture, out var data))
        {
            try
            {
                data = await httpClient.GetFromJsonAsync($"Resources/{culture}.json",
                    ResumeJsonContext.Default.DictionaryStringString) ?? [];
                _cache[culture] = data;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Loading resources for {Culture} failed", culture);
                data = [];
            }
        }

        _current = data;
    }
}
