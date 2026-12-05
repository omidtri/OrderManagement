using OrderManagement.Domain.Enums;

namespace OrderManagement.Application.Contracts.Responses.Orders;

public sealed class OrderResponse
{
    public int Id { get; set; }

    public int CustomerId { get; set; }

    public OrderStatus Status { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; }

    public List<OrderItemResponse> Items { get; set; } = new();
}