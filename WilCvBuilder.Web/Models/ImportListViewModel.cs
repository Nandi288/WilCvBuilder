namespace WilCvBuilder.Web.Models;

public class ImportListViewModel
{
    public string Username { get; set; } = string.Empty;

    public List<GitHubRepoDto> Repos { get; set; } = new();

    public List<string> SelectedNames { get; set; } = new();
}
