namespace WilCvBuilder.Web.Models;

public class PortfolioViewModel
{
    public string FullName { get; set; } = string.Empty;
    public string? Institution { get; set; }
    public string? Qualification { get; set; }
    public string TargetRole { get; set; } = string.Empty;
    public List<PortfolioProjectItem> Projects { get; set; } = new();
}

public class PortfolioProjectItem
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string TechStack { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public string? GitHubUrl { get; set; }
    public string? LiveDemoUrl { get; set; }
}
