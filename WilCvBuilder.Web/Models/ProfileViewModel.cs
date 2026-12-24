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

}