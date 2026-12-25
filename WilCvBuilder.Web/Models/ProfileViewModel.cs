using System.ComponentModel.DataAnnotations;

namespace WilCvBuilder.Web.Models;

public class ProfileViewModel
{
    [Required]
    [MaxLength(100, ErrorMessage = "Exceeds 100 characters")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Institution { get; set; }

    [MaxLength(100)]
    public string? Qualification { get; set; }

    [Required]
    [MaxLength(50)]
    public string TargetRole { get; set; } = string.Empty;

    [Phone]
    [MaxLength(20)]
    [Display(Name = "Phone number")]
    public string? PhoneNumber { get; set; }

    [MaxLength(40)]
    [RegularExpression(@"^[a-z0-9-]*$", ErrorMessage = "Use only lowercase letters, digits, and hyphens.")]
    [Display(Name = "Portfolio URL Slug")]
    public string? Slug { get; set; }

    [Display(Name = "Make my portfolio public")]
    public bool IsPublic { get; set; }

}