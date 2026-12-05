namespace OrderManagement.Domain.Entities;

public class Inventory : BaseEntity<int>
{
    public int ProductId { get; private set; }

    public int Quantity { get; private set; }

    public Product Product { get; private set; } = null!;

    public byte[] RowVersion { get; private set; } = null!;

    private Inventory()
    {
    }

    public Inventory(int productId, int quantity)
    {
        if (quantity < 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        ProductId = productId;
        Quantity = quantity;
    }

    public void Increase(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        Quantity = checked(Quantity + quantity);
        SetUpdatedAt();
    }

    public bool HasEnoughStock(int quantity)
    {
        return quantity > 0 && Quantity >= quantity;
    }
}