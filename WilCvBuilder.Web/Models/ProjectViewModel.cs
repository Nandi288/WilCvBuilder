using System.ComponentModel.DataAnnotations;

namespace WilCvBuilder.Web.Models;

public class ProjectViewModel
{
    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    [Display(Name = "Tech Stack")]
    public string TechStack { get; set; } = string.Empty;

    [Url]
    [MaxLength(500)]
    [Display(Name = "GitHub URL")]
    public string? GitHubUrl { get; set; }

    [Url]
    [MaxLength(500)]
    [Display(Name = "Live Demo URL")]
    public string? LiveDemoUrl { get; set; }

    [Required]
    [MaxLength(100)]
    [Display(Name = "Role Played")]
    public string RoleName { get; set; } = string.Empty;
}