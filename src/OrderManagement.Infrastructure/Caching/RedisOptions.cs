namespace OrderManagement.Infrastructure.Caching;

public sealed class RedisOptions
{
    public const string SectionName = "Redis";

    public string ConnectionString { get; set; } = "localhost:6379";

    public string InstanceName { get; set; } = "OrderManagement";

    public int ConnectTimeoutMilliseconds { get; set; } = 5000;

    public int SyncTimeoutMilliseconds { get; set; } = 3000;

    public int AsyncTimeoutMilliseconds { get; set; } = 3000;

    public int CircuitBreakerFailureThreshold { get; set; } = 5;

    public int CircuitBreakerDurationSeconds { get; set; } = 30;

    public int DistributedLockExpirySeconds { get; set; } = 15;
}