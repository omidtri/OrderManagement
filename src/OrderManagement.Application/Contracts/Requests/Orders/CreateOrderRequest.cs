namespace OrderManagement.Application.Contracts.Requests.Orders;

public sealed class CreateOrderRequest
{
    public int CustomerId { get; set; }

    public List<CreateOrderItemRequest> Items { get; set; } = new();
}
