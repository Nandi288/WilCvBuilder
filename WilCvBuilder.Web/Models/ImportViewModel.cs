using System.ComponentModel.DataAnnotations;

namespace WilCvBuilder.Web.Models;

public class ImportViewModel
{
    [Required(ErrorMessage = "Please enter your GitHub username.")]
    [MaxLength(39)]
    [RegularExpression(@"^[a-zA-Z0-9-]+$", ErrorMessage = "Use only letters, numbers, and hyphens for the GitHub username.")]
    [Display(Name = "GitHub username")]
    public string Username { get; set; } = string.Empty;
}
