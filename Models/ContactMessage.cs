using System.ComponentModel.DataAnnotations;

namespace VisonTechs.Web.Models;

public class ContactMessage
{
    [Required(ErrorMessage = "Please enter your name.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your email.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Company { get; set; }

    [Required(ErrorMessage = "Please select a service.")]
    public string Service { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please tell us about your project.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Message must be between 10 and 2000 characters.")]
    public string Message { get; set; } = string.Empty;

    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;
}
