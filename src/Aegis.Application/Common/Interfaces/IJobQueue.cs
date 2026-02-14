namespace Aegis.Application.Common.Interfaces;

public interface IJobQueue
{
    Task EnqueueAsync<T>(string queueName, T payload);
    Task<T?> DequeueAsync<T>(string queueName);
}
