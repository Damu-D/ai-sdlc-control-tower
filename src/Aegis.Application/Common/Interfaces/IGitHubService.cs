using Aegis.Domain.Entities;

namespace Aegis.Application.Common.Interfaces;

public interface IGitHubService
{
    Task UpdateCheckRunAsync(PullRequest pr, string status, string conclusion, string summary);
    Task PostCommentAsync(PullRequest pr, string body);
    Task<string> GetFileContentAsync(PullRequest pr, string filePath);
    Task<GitHubClient> GetInstallationClientAsync(long installationId); // Added this line
    Task<List<string>> GetChangedFilesAsync(PullRequest pr);
}
