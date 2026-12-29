using System.ComponentModel.DataAnnotations;

namespace WilCvBuilder.Web.Models;

public enum CvEntryKind
{
    Experience,
    Certification
}
public class CvEntry
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    public CvEntryKind Kind { get; set; }

    [Required]
    [MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Organisation { get; set; } = string.Empty;

    [Required]
    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }
}