using ErrorOr;
using FluentValidation;
using OrderManagement.Application.Common.Models;
using OrderManagement.Application.Contracts.Requests.Orders;
using OrderManagement.Application.Contracts.Responses.Orders;
using OrderManagement.Application.Features.Logic;
using OrderManagement.Application.Mapping;
using OrderManagement.Domain.Enums;
using OrderManagement.Domain.Errors;

namespace OrderManagement.Application.Features.Services;

public sealed class OrderService
{
    private readonly IOrderLogic _orderLogic;
    private readonly IValidator<CreateOrderRequest> _createValidator;
    private readonly IValidator<SearchOrdersRequest> _searchValidator;
    private readonly IValidator<BulkCreateOrdersRequest> _bulkCreateOrdersRequest;

    public OrderService(
        IOrderLogic orderLogic,
        IValidator<CreateOrderRequest> createValidator,
        IValidator<SearchOrdersRequest> searchValidator,
        IValidator<BulkCreateOrdersRequest> bulkCreateOrdersRequest)
    {
        _orderLogic = orderLogic;
        _createValidator = createValidator;
        _searchValidator = searchValidator;
        _bulkCreateOrdersRequest = bulkCreateOrdersRequest;
    }

    public async Task<ErrorOr<OrderResponse>> ChangeStatusAsync(
        int orderId,
        OrderStatus newStatus,
        CancellationToken cancellationToken)
    {
        var result = await _orderLogic.ChangeStatusAsync(
            orderId,
            newStatus,
            cancellationToken);

        if (result.IsError)
            return result.Errors;

        return result.Value.ToResponse();
    }

    public async Task<ErrorOr<OrderResponse>> CreateAsync(
        int customerId,
        CreateOrderRequest request,
        string idempotencyKey,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey) ||
            idempotencyKey.Length > 128)
        {
            return IdempotencyErrors.InvalidKey;
        }

        var validationResult = await _createValidator.ValidateAsync(
            request,
            cancellationToken);

        if (!validationResult.IsValid)
        {
            return validationResult.Errors
                .Select(x => Error.Validation(
                    code: x.ErrorCode,
                    description: x.ErrorMessage))
                .ToList();
        }

        var result = await _orderLogic.CreateAsync(
            customerId,
            request,
            idempotencyKey,
            cancellationToken);

        if (result.IsError)
            return result.Errors;

        return result.Value.ToResponse();
    }

    public async Task<ErrorOr<OrderResponse>> GetByIdAsync(
        int orderId,
        CancellationToken cancellationToken)
    {
        if (orderId <= 0)
            return Error.Validation(
                code: "Order.InvalidId",
                description: "Order id is invalid.");

        var result = await _orderLogic.GetByIdAsync(
            orderId,
            cancellationToken);

        if (result.IsError)
            return result.Errors;

        return result.Value.ToResponse();
    }

    public async Task<ErrorOr<PagedResponse<OrderResponse>>> SearchAsync(
        int customerId,
        SearchOrdersRequest request,
        CancellationToken cancellationToken)
    {
        var validationResult = await _searchValidator.ValidateAsync(
            request,
            cancellationToken);

        if (!validationResult.IsValid)
        {
            return validationResult.Errors
                .Select(x => Error.Validation(
                    code: x.ErrorCode,
                    description: x.ErrorMessage))
                .ToList();
        }

        var result = await _orderLogic.SearchAsync(
            customerId,
            request,
            cancellationToken);

        if (result.IsError)
            return result.Errors;

        return new PagedResponse<OrderResponse>
        {
            PageNumber = result.Value.PageNumber,
            PageSize = result.Value.PageSize,
            TotalCount = result.Value.TotalCount,
            Items = result.Value.Items
                .Select(x => x.ToResponse())
                .ToList()
        };
    }

    public async Task<ErrorOr<List<OrderResponse>>> BulkCreateAsync(
        BulkCreateOrdersRequest request,
        CancellationToken cancellationToken)
    {
        var validationResult = await _bulkCreateOrdersRequest.ValidateAsync(
            request,
            cancellationToken);

        if (!validationResult.IsValid)
        {
            return validationResult.Errors
                .Select(x => Error.Validation(
                    code: x.ErrorCode,
                    description: x.ErrorMessage))
                .ToList();
        }

        var result = await _orderLogic.BulkCreateAsync(
            request,
            cancellationToken);

        if (result.IsError)
            return result.Errors;

        return result.Value
            .Select(x => x.ToResponse())
            .ToList();
    }

    public async Task<ErrorOr<OrderResponse>> ConfirmAsync(
        int orderId,
        CancellationToken cancellationToken)
    {
        var result = await _orderLogic.ConfirmAsync(
            orderId,
            cancellationToken);

        if (result.IsError)
            return result.Errors;

        return result.Value.ToResponse();
    }

    public async Task<ErrorOr<Success>> DeleteAsync(
        int orderId,
        CancellationToken cancellationToken)
    {
        return await _orderLogic.DeleteAsync(
            orderId,
            cancellationToken);
    }
}