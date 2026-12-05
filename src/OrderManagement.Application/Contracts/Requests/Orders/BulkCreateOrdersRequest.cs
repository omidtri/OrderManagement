namespace OrderManagement.Application.Contracts.Requests.Orders;

public sealed class BulkCreateOrdersRequest
{
    public List<CreateOrderRequest> Orders { get; set; } = new();
}