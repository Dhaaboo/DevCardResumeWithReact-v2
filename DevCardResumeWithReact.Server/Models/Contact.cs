using System.ComponentModel.DataAnnotations;

namespace DevCardResumeWithReact.Server.Models;

public sealed class ContactRequest
{
    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(254, ErrorMessage = "Email must be 254 characters or fewer.")]
    public string Email { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Service must be 50 characters or fewer.")]
    public string? Service { get; set; }

    [Required(ErrorMessage = "Message is required.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Message must be between 10 and 2000 characters.")]
    public string Message { get; set; } = string.Empty;
}

public sealed record ContactResponse(string Message, Guid Reference);
