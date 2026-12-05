using ErrorOr;
using OrderManagement.Application.Common.Models;
using OrderManagement.Application.Contracts.Requests.Orders;
using OrderManagement.Application.ViewModels;

namespace OrderManagement.Application.Features.Logic;

public interface IOrderLogic
{
    Task<ErrorOr<OrderViewModel>> CreateAsync(
        CreateOrderRequest request,
        string idempotencyKey,
        CancellationToken cancellationToken);

    Task<ErrorOr<OrderViewModel>> GetByIdAsync(
        int orderId,
        CancellationToken cancellationToken);

    Task<ErrorOr<PagedResponse<OrderViewModel>>> SearchAsync(
        SearchOrdersRequest request,
        CancellationToken cancellationToken);

    Task<ErrorOr<List<OrderViewModel>>> BulkCreateAsync(
        BulkCreateOrdersRequest request,
        CancellationToken cancellationToken);
}