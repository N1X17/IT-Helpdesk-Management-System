using System.ComponentModel.DataAnnotations;

namespace ITHMS.Models.ViewModels;

public class RegisterViewModel
{
    [StringLength(80)]
    [Required (ErrorMessage="Full name is required")]
    public string? FullName { get; set; }

    [StringLength(120)]
    [Required(ErrorMessage ="Email is required")]
    [EmailAddress (ErrorMessage ="Enter a valid email address")]
    public string? Email { get; set; }

    [Required (ErrorMessage ="Password is required")]
    [MinLength(6, ErrorMessage ="Password must be at least 6 characters")]
    public string? Password { get; set; }

    [Required (ErrorMessage ="Please confirm your password")]
    [Compare("Password", ErrorMessage ="Passwords do not match")]
    public string? ConfirmPassword { get; set; }
}
