using Aegis.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace Aegis.Infrastructure.Services;

public class AiService : IAiService
{
    private readonly ILogger<AiService> _logger;

    public AiService(ILogger<AiService> logger)
    {
        _logger = logger;
    }

    public async Task<string> AnalyzeDiffAsync(string diff, string dataClassification)
    {
        _logger.LogInformation($"[AI] Analysis requested for diff (Class: {dataClassification})");
        return "AI Analysis: The changes look safe but touch authentication logic.";
    }

    public async Task<string> RedactSensitiveDataAsync(string input)
    {
        return input.Replace("password", "***");
    }
}
