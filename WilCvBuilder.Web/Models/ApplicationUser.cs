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

    [Required]
    [MaxLength(50)]
    [PersonalData]
    public string TargetRole { get; set; } = string.Empty;



}