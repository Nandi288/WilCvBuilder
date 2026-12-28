using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using WilCvBuilder.Web.Models;

namespace WilCvBuilder.Web.Services;

public class GitHubService(HttpClient httpClient, ILogger<GitHubService> _logger) : IGitHubService
{

    private static readonly Regex UsernameRegex = new(
        @"^[a-zA-Z0-9-]{1,39}$",
        RegexOptions.Compiled);


    public async Task<List<GitHubRepoDto>?> GetPublicReposAsync(string username)
    {
        // 1. Validate first: reject blank or invalid usernames without calling GitHub
        if (string.IsNullOrWhiteSpace(username))
        {
            return null;
        }

        if (!UsernameRegex.IsMatch(username))
        {
            return null;
        }

        // 2. Build relative path with Uri.EscapeDataString as a second layer of defence
        var encodedUsername = Uri.EscapeDataString(username);
        var requestUri = $"users/{encodedUsername}/repos?per_page=30&sort=updated";

        // 3. Call GitHub and swallow network/HTTP/timeout failures gracefully
        try
        {
            return await httpClient.GetFromJsonAsync<List<GitHubRepoDto>>(requestUri);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "GitHub API HTTP request failed for user {Username}.", username);
            return null;
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogWarning(ex, "GitHub API request timed out for user {Username}.", username);
            return null;
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Failed to deserialize GitHub API response for user {Username}.", username);
            return null;
        }
    }
}