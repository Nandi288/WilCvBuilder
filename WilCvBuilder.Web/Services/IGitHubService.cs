using WilCvBuilder.Web.Models;

namespace WilCvBuilder.Web.Services;

public interface IGitHubService
{
    Task<List<GitHubRepoDto>?> GetPublicReposAsync(string username);
}