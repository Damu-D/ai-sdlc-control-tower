namespace Aegis.Application.Common.Interfaces;

public interface IAiService
{
    Task<string> AnalyzeDiffAsync(string diff, string dataClassification);
    Task<string> RedactSensitiveDataAsync(string input);
}
