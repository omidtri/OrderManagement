using OrderManagement.Domain.Enums;

namespace OrderManagement.Application.ViewModels;

public sealed class OrderViewModel
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public OrderStatus Status { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public byte[]? RowVersion { get; set; }

    public List<OrderItemViewModel> Items { get; set; } = new();
}