using ErrorOr;
using OrderManagement.Application.Common.Models;
using OrderManagement.Application.Contracts.Requests.Orders;
using OrderManagement.Application.ViewModels;
using OrderManagement.Domain.Enums;

namespace OrderManagement.Application.Features.Logic;

public interface IOrderLogic
{
    Task<ErrorOr<OrderViewModel>> CreateAsync(
        int customerId,
        CreateOrderRequest request,
        string idempotencyKey,
        CancellationToken cancellationToken);

    Task<ErrorOr<OrderViewModel>> GetByIdAsync(
        int orderId,
        CancellationToken cancellationToken);

    Task<ErrorOr<PagedResponse<OrderViewModel>>> SearchAsync(
        int customerId,
        SearchOrdersRequest request,
        CancellationToken cancellationToken);

    Task<ErrorOr<List<OrderViewModel>>> BulkCreateAsync(
        BulkCreateOrdersRequest request,
        CancellationToken cancellationToken);

    Task<ErrorOr<OrderViewModel>> ConfirmAsync(
        int orderId,
        CancellationToken cancellationToken);

    Task<ErrorOr<OrderViewModel>> ChangeStatusAsync(
        int orderId,
        OrderStatus newStatus,
        CancellationToken cancellationToken);

    Task<ErrorOr<Success>> DeleteAsync(
        int orderId,
        CancellationToken cancellationToken);
}