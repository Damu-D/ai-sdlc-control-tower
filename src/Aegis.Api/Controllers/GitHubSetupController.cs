using Aegis.Infrastructure.Persistence;
using Aegis.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Aegis.Api.Controllers;

[ApiController]
[Route("setup/github")]
public class GitHubSetupController : ControllerBase
{
    private readonly ILogger<GitHubSetupController> _logger;
    private readonly AegisDbContext _dbContext;

    public GitHubSetupController(ILogger<GitHubSetupController> logger, AegisDbContext dbContext)
    {
        _logger = logger;
        _dbContext = dbContext;
    }

    [HttpPost("events")]
    public async Task<IActionResult> HandleSetupEvent([FromBody] JsonElement payload)
    {
        try
        {
            if (payload.TryGetProperty("action", out var actionProp))
            {
                var action = actionProp.GetString();
                
                // Track Installation
                if (payload.TryGetProperty("installation", out var installProp))
                {
                    var installationId = installProp.GetProperty("id").GetInt64();
                    var accountLogin = installProp.GetProperty("account").GetProperty("login").GetString();

                    _logger.LogInformation($"GitHub App Installation {action}: ID={installationId} Account={accountLogin}");

                    // Ideally store in a 'Tenants' or 'Installations' table
                    // For V1, we log it and verify we can receive events.
                    // If we had a Tenant table:
                    // var tenant = new Tenant { Name = accountLogin, InstallationId = installationId };
                    // _dbContext.Tenants.Add(tenant);
                    // await _dbContext.SaveChangesAsync();
                }
            }

            return Ok();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing setup event.");
            return BadRequest("Invalid Payload");
        }
    }

    [HttpGet("callback")]
    public IActionResult SetupCallback(string code, string installation_id, string setup_action)
    {
        // GitHub redirects here after install
        _logger.LogInformation($"Setup Callback: Code={code}, InstallId={installation_id}, Action={setup_action}");
        
        // Redirect to Frontend Dashboard with success message
        return Redirect($"http://localhost:3000/?setup=success&install_id={installation_id}");
    }
}
