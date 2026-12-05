namespace OrderManagement.Application.Contracts.Requests.Orders;

public sealed class CreateOrderItemRequest
{
    public int ProductId { get; set; }

    public int Quantity { get; set; }
}