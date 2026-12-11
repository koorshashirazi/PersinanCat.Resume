using System.ComponentModel.DataAnnotations;

namespace PersianCat.Resume.Models;

/// <summary>
/// مدل فرم تماس. ErrorMessage کلید بومی‌سازی است و LocalizedDataAnnotationsValidator آن را ترجمه می‌کند.
/// </summary>
public sealed class ContactFormModel
{
    [Required(ErrorMessage = "NameRequired")]
    [MinLength(2, ErrorMessage = "NameTooShort")]
    [MaxLength(80, ErrorMessage = "NameTooLong")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "EmailRequired")]
    [EmailAddress(ErrorMessage = "EmailInvalid")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "SubjectRequired")]
    [MinLength(10, ErrorMessage = "SubjectTooShort")]
    [MaxLength(120, ErrorMessage = "SubjectTooLong")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "MessageRequired")]
    [MinLength(10, ErrorMessage = "MessageTooShort")]
    [MaxLength(2000, ErrorMessage = "MessageTooLong")]
    public string Message { get; set; } = string.Empty;
}
