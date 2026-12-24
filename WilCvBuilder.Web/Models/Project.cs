using System.ComponentModel.DataAnnotations;

namespace WilCvBuilder.Web.Models;

public class Project
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string TechStack { get; set; } = string.Empty;

    [Url]
    [MaxLength(500)]
    public string? GitHubUrl { get; set; }

    [Url]
    [MaxLength(500)]
    public string? LiveDemoUrl { get; set; }

    [Required]
    [MaxLength(100)]
    public string RoleName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;


}