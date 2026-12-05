using OrderManagement.Domain.Enums;

namespace OrderManagement.Application.Contracts.Requests.Orders;

public sealed class SearchOrdersRequest
{
    public int? CustomerId { get; set; }

    public OrderStatus? Status { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}
