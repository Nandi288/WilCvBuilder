using System.ComponentModel.DataAnnotations;
using WilCvBuilder.Web.Models;

namespace WilCvBuilder.Web.Models;

public class CvEntryViewModel : IValidatableObject
{
    [Required]
    [Display(Name = "Entry type")]
    public CvEntryKind Kind { get; set; }

    [Required]
    [MaxLength(120)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Organisation { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Start date")]
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; }

    [Display(Name = "End date")]
    [DataType(DataType.Date)]
    public DateTime? EndDate { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Kind != CvEntryKind.Certification &&
            EndDate.HasValue &&
            EndDate.Value < StartDate)
        {
            yield return new ValidationResult(
                "End date cannot be before start date.",
                new[] { nameof(EndDate) });
        }
    }
}
