namespace WilCvBuilder.Web.Models;

public record ProjectDto(
    int Id,
    string Title,
    string TechStack,
    string RoleName,
    string Description,
    string? GitHubUrl,
    string? LiveDemoUrl);
