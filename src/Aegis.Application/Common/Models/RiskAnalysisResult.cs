namespace Aegis.Application.Common.Models;

public class RiskAnalysisResult
{
    public double Score { get; set; }
    public string Level { get; set; } = "Low";
    public List<string> RiskFactors { get; set; } = new();
    public List<AuditLogEntry> AuditLogs { get; set; } = new();
}

public class AuditLogEntry
{
    public string Action { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
