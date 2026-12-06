using OrderManagement.Domain.Enums;

namespace OrderManagement.Domain.Entities;

public class IdempotencyRecord : BaseEntity<long>
{
    public string Scope { get; private set; } = null!;

    public string Key { get; private set; } = null!;

    public string RequestHash { get; private set; } = null!;

    public IdempotencyStatus Status { get; private set; }

    public int? ResponseStatusCode { get; private set; }

    public string? ResponseBody { get; private set; }

    public DateTime ExpiresAt { get; private set; }

    public DateTime? CompletedAt { get; private set; }

    private IdempotencyRecord()
    {
    }

    public IdempotencyRecord(
        string scope,
        string key,
        string requestHash,
        DateTime expiresAt)
    {
        Scope = scope;
        Key = key;
        RequestHash = requestHash;
        ExpiresAt = expiresAt;
        Status = IdempotencyStatus.Processing;
    }

    public void Complete(
        int responseStatusCode,
        string responseBody)
    {
        if (Status != IdempotencyStatus.Processing)
            throw new InvalidOperationException(
                "Idempotency record is not processing.");

        ResponseStatusCode = responseStatusCode;
        ResponseBody = responseBody;
        Status = IdempotencyStatus.Completed;
        CompletedAt = DateTime.UtcNow;

        SetUpdatedAt();
    }

    public void Fail()
    {
        if (Status != IdempotencyStatus.Processing)
            throw new InvalidOperationException(
                "Idempotency record is not processing.");

        Status = IdempotencyStatus.Failed;
        SetUpdatedAt();
    }

    public bool IsExpired()
    {
        return ExpiresAt <= DateTime.UtcNow;
    }
}
