using Aegis.Application.Common.Interfaces;
using Aegis.Application.Common.Models;
using Aegis.Domain.Entities;

namespace Aegis.Application.Services;

public class RiskService
{
    private readonly IIncidentRepository _incidentRepository;

    public RiskService(IIncidentRepository incidentRepository)
    {
        _incidentRepository = incidentRepository;
    }

    public async Task<RiskAnalysisResult> AnalyzeRiskAsync(PullRequest pr, List<string> changedFiles)
    {
        var result = new RiskAnalysisResult();
        double score = 0;

        // Base Risk: Diff Size
        if (changedFiles.Count > 20) 
        {
            score += 10;
            result.RiskFactors.Add("Large Diff (>20 files)");
        }
        
        // Sensitive Areas
        bool touchesAuth = changedFiles.Any(f => f.Contains("Auth") || f.Contains("Security"));
        bool touchesInfra = changedFiles.Any(f => f.Contains("Infrastructure") || f.Contains("Docker"));
        
        if (touchesAuth)
        {
            score += 30;
            result.RiskFactors.Add("Modifies Auth/Security components");
        }
        
        if (touchesInfra)
        {
            score += 20;
            result.RiskFactors.Add("Modifies Infrastructure");
        }

        // Incidents (Add-on Feature: Incident Learning)
        var activeIncidents = await _incidentRepository.GetActiveIncidentsAsync();
        foreach (var incident in activeIncidents)
        {
            foreach (var area in incident.AffectedAreas)
            {
                // Simple pattern matching for MVP
                if (changedFiles.Any(f => f.Contains(area.RepoName) && f.Contains(area.FilePathPattern.Replace("*", ""))))
                {
                    score += 40;
                    result.RiskFactors.Add($"Relates to Active Incident: {incident.Title}");
                }
            }
        }

        // Cap Score
        if (score > 100) score = 100;

        result.Score = score;
        result.Level = score switch
        {
            >= 80 => "Critical",
            >= 50 => "High",
            >= 20 => "Medium",
            _ => "Low"
        };
        
        result.AuditLogs.Add(new AuditLogEntry { Action = "RiskCalculated", Details = $"Score: {score}, Level: {result.Level}" });

        return result;
    }
}
