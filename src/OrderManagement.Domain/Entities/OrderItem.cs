namespace OrderManagement.Domain.Entities;

public class OrderItem : BaseEntity<int>
{
    public int OrderId { get; private set; }

    public int ProductId { get; private set; }

    public string ProductName { get; private set; } = null!;

    public decimal UnitPrice { get; private set; }

    public int Quantity { get; private set; }

    public decimal TotalPrice => UnitPrice * Quantity;

    public Order Order { get; private set; } = null!;

    public Product Product { get; private set; } = null!;

    private OrderItem()
    {
    }

    internal OrderItem(
        int orderId,
        int productId,
        string productName,
        decimal unitPrice,
        int quantity)
    {
        OrderId = orderId;
        ProductId = productId;
        ProductName = productName;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    internal void IncreaseQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        Quantity = checked(Quantity + quantity);
        SetUpdatedAt();
    }
}