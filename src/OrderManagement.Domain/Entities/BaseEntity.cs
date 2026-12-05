namespace OrderManagement.Domain.Entities;

public abstract class BaseEntity<TKey> where TKey : notnull
{
    public TKey Id { get; protected set; }

    public DateTime CreatedAt { get; protected set; }

    public DateTime? UpdatedAt { get; protected set; }

    public void SetUpdatedAt()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}