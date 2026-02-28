using Aegis.Application.Common.Interfaces;
using Aegis.Application.UseCases;
using Aegis.Domain.Entities;
using Aegis.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace Aegis.Api.Controllers;

[ApiController]
[Route("webhook/github")]
public class GitHubWebhookController : ControllerBase
{
    private readonly ILogger<GitHubWebhookController> _logger;
    private readonly AegisDbContext _dbContext;
    private readonly IConfiguration _configuration;

    public GitHubWebhookController(
        ILogger<GitHubWebhookController> logger, 
        AegisDbContext dbContext,
        IConfiguration configuration)
    {
        _logger = logger;
        _dbContext = dbContext;
        _configuration = configuration;
    }

    [HttpPost]
    public async Task<IActionResult> ReceiveWebhook()
    {
        // 1. Validate Signature
        string? signature = Request.Headers["X-Hub-Signature-256"];
        string? eventType = Request.Headers["X-GitHub-Event"];
        string? deliveryId = Request.Headers["X-GitHub-Delivery"];
        
        using var reader = new StreamReader(Request.Body);
        var body = await reader.ReadToEndAsync();

        if (!IsValidSignature(body, signature))
        {
            _logger.LogWarning("Invalid GitHub Signature.");
            return Unauthorized("Invalid Signature");
        }

        if (string.IsNullOrEmpty(deliveryId)) return BadRequest("Missing Delivery ID");

        // 2. Idempotency Check
        if (await _dbContext.GitHubEvents.AnyAsync(e => e.DeliveryId == deliveryId))
        {
            _logger.LogInformation($"Duplicate Event {deliveryId} skipped.");
            return Ok(); // Idempotent success
        }

        // 3. Transactional Outbox
        using var transaction = await _dbContext.Database.BeginTransactionAsync();
        try
        {
            var gitHubEvent = new GitHubEvent
            {
                EventType = eventType ?? "unknown",
                DeliveryId = deliveryId,
                PayloadJson = body,
                Processed = false
            };
            _dbContext.GitHubEvents.Add(gitHubEvent);

            var outboxMessage = new OutboxMessage
            {
                Type = "GitHubEvent",
                Payload = body,
                CreatedAt = DateTime.UtcNow
            };
            _dbContext.OutboxMessages.Add(outboxMessage);

            await _dbContext.SaveChangesAsync();
            await transaction.CommitAsync();
            
            _logger.LogInformation($"Event {deliveryId} persisted to Outbox.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to persist webhook.");
            await transaction.RollbackAsync();
            return StatusCode(500);
        }

        return Ok();
    }

    private bool IsValidSignature(string body, string? signatureHeader)
    {
        if (string.IsNullOrEmpty(signatureHeader)) return false;

        var secret = _configuration["GitHub:WebhookSecret"];
        if (string.IsNullOrEmpty(secret)) return true; // Dev mode convenience

        var key = Encoding.UTF8.GetBytes(secret);
        var sha256 = new HMACSHA256(key);
        var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(body));
        var expectedSignature = "sha256=" + BitConverter.ToString(hash).Replace("-", "").ToLower();

        return SecureEquals(signatureHeader, expectedSignature);
    }

    private bool SecureEquals(string a, string b)
    {
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(a), 
            Encoding.UTF8.GetBytes(b));
    }
}
