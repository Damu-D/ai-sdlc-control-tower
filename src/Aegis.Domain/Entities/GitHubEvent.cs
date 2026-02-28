namespace Aegis.Domain.Entities;

public class GitHubEvent : BaseEntity
{
    public string EventType { get; set; } = string.Empty; // pull_request, push, etc.
    public string DeliveryId { get; set; } = string.Empty; // X-GitHub-Delivery
    public string PayloadJson { get; set; } = string.Empty;
    public string Sender { get; set; } = string.Empty;
    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;
    public bool Processed { get; set; }
}
