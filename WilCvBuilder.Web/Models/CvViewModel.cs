namespace WilCvBuilder.Web.Models;

public class CvViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string TargetRole { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public string? Location { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? PortfolioUrl { get; set; }
    public string? QrSvg { get; set; }
    public int? GraduationYear { get; set; }
    public string? Institution { get; set; }
    public string? Qualification { get; set; }
    public List<string> SkillList { get; set; } = new();
    public List<CvProjectItem> Projects { get; set; } = new();
    public List<CvEntryItem> Experience { get; set; } = new();
    public List<CvEntryItem> Certifications { get; set; } = new();
}

public class CvEntryItem
{
    public string Title { get; set; } = string.Empty;
    public string Organisation { get; set; } = string.Empty;
    public string Dates { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class CvProjectItem
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TechStack { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public string? GitHubUrl { get; set; }
    public string? LiveDemoUrl { get; set; }
}
