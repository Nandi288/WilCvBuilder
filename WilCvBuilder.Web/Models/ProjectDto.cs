namespace WilCvBuilder.Web.Models;

public record ProjectDto(
    int Id,
    string Title,
    string TechStack,
    string RoleName,
    string? GitHubUrl,
    string? LiveDemoUrl);
