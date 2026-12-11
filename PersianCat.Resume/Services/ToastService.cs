namespace PersianCat.Resume.Services;

public enum ToastType
{
    Success,
    Error,
    Warning,
    Info
}

public sealed record ToastMessage(Guid Id, string Message, ToastType Type, TimeSpan Duration);

/// <summary>
/// سرویس مرکزی Toast. هر Component می‌تواند پیام بفرستد و ToastHost آن‌ها را با aria-live نمایش می‌دهد.
/// </summary>
public sealed class ToastService
{
    private const int MaxVisible = 3;
    private readonly List<ToastMessage> _toasts = [];

    public IReadOnlyList<ToastMessage> Toasts => _toasts;

    public event Action? Changed;

    public void Show(string message, ToastType type = ToastType.Info, TimeSpan? duration = null)
    {
        // پیام‌های خطا بیشتر روی صفحه می‌مانند تا فرصت خواندن باشد
        var toast = new ToastMessage(Guid.NewGuid(), message, type,
            duration ?? (type == ToastType.Error ? TimeSpan.FromSeconds(8) : TimeSpan.FromSeconds(5)));

        _toasts.Add(toast);
        if (_toasts.Count > MaxVisible)
        {
            _toasts.RemoveAt(0);
        }

        Changed?.Invoke();
    }

    public void ShowSuccess(string message) => Show(message, ToastType.Success);

    public void ShowError(string message) => Show(message, ToastType.Error);

    public void ShowWarning(string message) => Show(message, ToastType.Warning);

    public void ShowInfo(string message) => Show(message, ToastType.Info);

    public void Dismiss(Guid id)
    {
        if (_toasts.RemoveAll(t => t.Id == id) > 0)
        {
            Changed?.Invoke();
        }
    }
}
