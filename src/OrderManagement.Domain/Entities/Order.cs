using ErrorOr;
using OrderManagement.Domain.Enums;
using OrderManagement.Domain.Errors;

namespace OrderManagement.Domain.Entities;

public class Order : BaseEntity<int>
{
    public int CustomerId { get; private set; }

    public OrderStatus Status { get; private set; }

    public decimal TotalAmount { get; private set; }

    public Customer Customer { get; private set; } = null!;

    private readonly List<OrderItem> _items = [];

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    // SQL Server RowVersion
    public byte[] RowVersion { get; private set; } = null!;

    private Order()
    {
    }

    public Order(int customerId)
    {
        CustomerId = customerId;
        Status = OrderStatus.Pending;
    }

    public ErrorOr<Success> AddItem(
        int productId,
        string productName,
        decimal unitPrice,
        int quantity)
    {
        if (Status != OrderStatus.Pending)
            return OrderErrors.CannotModifyNonPendingOrder;

        if (quantity <= 0)
            return OrderErrors.InvalidQuantity;

        if (unitPrice < 0)
            return OrderErrors.InvalidPrice;

        var existingItem = _items.FirstOrDefault(
            x => x.ProductId == productId);

        if (existingItem is not null)
        {
            existingItem.IncreaseQuantity(quantity);
        }
        else
        {
            _items.Add(new OrderItem(
                Id,
                productId,
                productName,
                unitPrice,
                quantity));
        }

        RecalculateTotal();
        SetUpdatedAt();

        return Result.Success;
    }

    public ErrorOr<Success> RemoveItem(int productId)
    {
        if (Status != OrderStatus.Pending)
            return OrderErrors.CannotModifyNonPendingOrder;

        var item = _items.FirstOrDefault(
            x => x.ProductId == productId);

        if (item is null)
            return OrderErrors.ItemNotFound;

        _items.Remove(item);

        RecalculateTotal();
        SetUpdatedAt();

        return Result.Success;
    }

    public ErrorOr<Success> ChangeStatus(OrderStatus newStatus)
    {
        if (Status == OrderStatus.Pending &&
            newStatus != OrderStatus.Confirmed)
        {
            return OrderErrors.InvalidStatusTransition;
        }

        if (Status == OrderStatus.Confirmed &&
            newStatus != OrderStatus.Shipped)
        {
            return OrderErrors.InvalidStatusTransition;
        }

        if (Status == OrderStatus.Shipped &&
            newStatus != OrderStatus.Delivered)
        {
            return OrderErrors.InvalidStatusTransition;
        }

        if (Status == OrderStatus.Delivered)
        {
            return OrderErrors.InvalidStatusTransition;
        }

        Status = newStatus;
        SetUpdatedAt();

        return Result.Success;
    }

    private void RecalculateTotal()
    {
        TotalAmount = _items.Sum(x => x.TotalPrice);
    }
}