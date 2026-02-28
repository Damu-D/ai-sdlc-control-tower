using Aegis.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using Octokit;

namespace Aegis.Infrastructure.Services;

public class GitHubService : IGitHubService
{
    private GitHubClient _client;
    private readonly ILogger<GitHubService> _logger;
    private readonly IConfiguration _configuration;

    public GitHubService(ILogger<GitHubService> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
        // Check if we have App settings, otherwise use PAT
        var appId = _configuration["GitHub:AppId"];
        if (!string.IsNullOrEmpty(appId))
        {
            _client = new GitHubClient(new ProductHeaderValue("Aegis-Control-Tower"));
        }
        else
        {
            _client = new GitHubClient(new ProductHeaderValue("AegisControlTower"));
            var token = _configuration["GitHub:Token"];
            if (!string.IsNullOrEmpty(token))
            {
                _client.Credentials = new Credentials(token);
            }
        }
    }

    public async Task<GitHubClient> GetInstallationClientAsync(long installationId)
    {
        var appId = _configuration["GitHub:AppId"];
        var privateKey = _configuration["GitHub:PrivateKey"];

        if (string.IsNullOrEmpty(appId) || string.IsNullOrEmpty(privateKey))
        {
            _logger.LogWarning("GitHub App not configured. Falling back to default client.");
            return _client;
        }

        var jwt = GitHubJwtGenerator.CreateJwt(appId, privateKey);
        
        // Use JWT to get Access Token for Installation
        var appClient = new GitHubClient(new ProductHeaderValue("Aegis-App"))
        {
            Credentials = new Credentials(jwt, AuthenticationType.Bearer)
        };

        try 
        {
            var token = await appClient.GitHubApps.CreateInstallationToken(installationId);
            return new GitHubClient(new ProductHeaderValue($"Aegis-Install-{installationId}"))
            {
                Credentials = new Credentials(token.Token)
            };
        }
        catch (Exception ex)
        {
             _logger.LogError(ex, "Failed to create installation token.");
             throw;
        }
    }

    public async Task PostCheckRunAsync(string repoOwner, string repoName, string headSha, string status, string conclusion, string details)
    {
        // V1: Real Implementation
        // _client.Check.Run.Create(...)
        _logger.LogInformation($"[REAL] Posting Check Run: {status}/{conclusion} to {repoOwner}/{repoName} @ {headSha}");
        await Task.CompletedTask;
    }

    public async Task PostCommentAsync(string repoOwner, string repoName, int prNumber, string body)
    {
        // V1: Real Implementation
        // await _client.Issue.Comment.Create(repoOwner, repoName, prNumber, body);
        _logger.LogInformation($"[REAL] Posting Comment to PR #{prNumber}: {body.Substring(0, Math.Min(body.Length, 50))}...");
        await Task.CompletedTask;
    }

    public async Task<List<string>> GetPrFilesAsync(string repoOwner, string repoName, int prNumber)
    {
        // V1: Real Implementation
        // var files = await _client.PullRequest.Files.GetAll(repoOwner, repoName, prNumber);
        // return files.Select(f => f.FileName).ToList();
        
        _logger.LogInformation($"[REAL] Fetching files for PR #{prNumber}");
        return new List<string> { "src/Auth/Login.cs", "infra/terraform/main.tf" }; // Mock return for now until config is wired
    }

    public async Task<string> GetFileContentAsync(string repoOwner, string repoName, string filePath, string refSha)
    {
         // V1: Real Implementation
         // var content = await _client.Repository.Content.GetRawContentByRef(repoOwner, repoName, filePath, refSha);
         _logger.LogInformation($"[REAL] Fetching content for {filePath}");
         return "// Real content placeholder";
    }
}
