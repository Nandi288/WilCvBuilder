using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace WilCvBuilder.Web.Models;


public class ApplicationUser : IdentityUser
{
    [Required]
    [MaxLength(100, ErrorMessage = "Exceeds 100 characters")]
    [PersonalData]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(100)]
    [PersonalData]
    public string? Institution { get; set; }

    [MaxLength(100)]
    [PersonalData]
    public string? Qualification { get; set; }

    [MaxLength(600)]
    [PersonalData]
    public string? Summary { get; set; }

    [MaxLength(100)]
    [PersonalData]
    public string? Location { get; set; }

    [MaxLength(200)]
    [PersonalData]
    public string? LinkedInUrl { get; set; }

    [PersonalData]
    public int? GraduationYear { get; set; }

    [MaxLength(500)]
    [PersonalData]
    public string? Skills { get; set; }

    [Required]
    [MaxLength(50)]
    [PersonalData]
    public string TargetRole { get; set; } = string.Empty;

    [MaxLength(40)]
    [RegularExpression(@"^[a-z0-9-]+$", ErrorMessage = "Slug can only contain lowercase letters, digits, and hyphens.")]
    public string? Slug { get; set; }

    public bool IsPublic { get; set; } = false;



}