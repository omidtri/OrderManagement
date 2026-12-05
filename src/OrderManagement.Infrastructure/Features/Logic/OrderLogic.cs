using ErrorOr;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Application.Common.Models;
using OrderManagement.Application.Contracts.Requests.Orders;
using OrderManagement.Application.Features.Logic;
using OrderManagement.Application.ViewModels;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Errors;
using OrderManagement.Infrastructure.Persistence.UnitOfWork;
using OrderManagement.Application.Mapping;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using OrderManagement.Domain.Enums;

namespace OrderManagement.Infrastructure.Features.Logic;

public sealed class OrderLogic(UnitOfWork unitOfWork) : IOrderLogic
{
    public async Task<ErrorOr<OrderViewModel>> CreateAsync(
        CreateOrderRequest request,
        string idempotencyKey,
        CancellationToken cancellationToken)
    {
        const string scope = "orders:create";

        var requestHash = CalculateRequestHash(request);

        ErrorOr<OrderViewModel> result =
            Error.Unexpected(
                code: "Order.CreationFailed",
                description: "Order creation failed.");

        await unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var existingRecord = await unitOfWork.IdempotencyRecordRepository
                    .Get(asNoTracking: false)
                    .FirstOrDefaultAsync(
                        x => x.Scope == scope &&
                             x.Key == idempotencyKey,
                        ct);

                if (existingRecord != null)
                {
                    if (existingRecord.RequestHash != requestHash)
                    {
                        result = IdempotencyErrors.KeyPayloadMismatch;
                        return;
                    }

                    if (existingRecord.IsExpired())
                    {
                        result = IdempotencyErrors.InvalidKey;
                        return;
                    }

                    if (existingRecord.Status ==
                        IdempotencyStatus.Completed)
                    {
                        var previousResult =
                            JsonSerializer.Deserialize<OrderViewModel>(
                                existingRecord.ResponseBody!);

                        result = previousResult != null ?
                            previousResult :
                            Error.Unexpected(
                                code: "Idempotency.InvalidResponse",
                                description: "Stored idempotency response is invalid.");

                        return;
                    }

                    result = IdempotencyErrors.DuplicateRequest;
                    return;
                }

                var customer = await unitOfWork.CustomerRepository
                    .Get(g => g.Id == request.CustomerId)
                    .FirstOrDefaultAsync(cancellationToken);

                if (customer is null)
                {
                    result = CustomerErrors.NotFound;
                    return;
                }

                var productIds = request.Items
                    .Select(x => x.ProductId)
                    .Distinct()
                    .ToList();

                var products = await unitOfWork.ProductRepository
                    .Get()
                    .Where(x => productIds.Contains(x.Id))
                    .ToListAsync(ct);

                if (products.Count != productIds.Count)
                {
                    result = ProductErrors.NotFound;
                    return;
                }

                var productDictionary = products.ToDictionary(
                    x => x.Id);

                foreach (var item in request.Items)
                {
                    var product = productDictionary[item.ProductId];

                    if (!product.IsActive)
                    {
                        result = ProductErrors.Inactive;
                        return;
                    }

                    if (product.Price < 0)
                    {
                        result = ProductErrors.InvalidPrice;
                        return;
                    }
                }

                var order = new Order(request.CustomerId);

                foreach (var item in request.Items)
                {
                    var product = productDictionary[item.ProductId];

                    var addItemResult = order.AddItem(
                        product.Id,
                        product.Name,
                        product.Price,
                        item.Quantity);

                    if (addItemResult.IsError)
                    {
                        result = addItemResult.Errors;
                        return;
                    }
                }

                var viewModel = order.ToViewModel();

                var record = new IdempotencyRecord(
                    scope,
                    idempotencyKey,
                    requestHash,
                    DateTime.UtcNow.AddHours(24));

                record.Complete(
                    responseStatusCode: 201,
                    responseBody: JsonSerializer.Serialize(viewModel));

                await unitOfWork.OrderRepository
                    .InsertAsync(order, ct);

                await unitOfWork.IdempotencyRecordRepository
                    .InsertAsync(record, ct);

                result = viewModel;
            },
            cancellationToken);

        return result;
    }

    private static string CalculateRequestHash(
        CreateOrderRequest request)
    {
        var normalizedRequest = new
        {
            request.CustomerId,
            Items = request.Items
                .OrderBy(x => x.ProductId)
                .Select(x => new
                {
                    x.ProductId,
                    x.Quantity
                })
                .ToList()
        };

        var json = JsonSerializer.Serialize(normalizedRequest);

        var bytes = SHA256.HashData(
            Encoding.UTF8.GetBytes(json));

        return Convert.ToHexString(bytes);
    }

    public async Task<ErrorOr<OrderViewModel>> GetByIdAsync(
        int orderId,
        CancellationToken cancellationToken)
    {
        var order = await unitOfWork.OrderRepository
            .Get()
            .Include(x => x.Items)
            .FirstOrDefaultAsync(
                x => x.Id == orderId,
                cancellationToken);

        if (order is null)
            return OrderErrors.NotFound;

        return order.ToViewModel();
    }

    public async Task<ErrorOr<PagedResponse<OrderViewModel>>> SearchAsync(
        SearchOrdersRequest request,
        CancellationToken cancellationToken)
    {
        var query = unitOfWork.OrderRepository
            .Get()
            .Include(x => x.Items)
            .AsQueryable();

        if (request.CustomerId.HasValue)
        {
            query = query.Where(
                x => x.CustomerId == request.CustomerId.Value);
        }

        if (request.Status.HasValue)
        {
            query = query.Where(
                x => x.Status == request.Status.Value);
        }

        if (request.FromDate.HasValue)
        {
            query = query.Where(
                x => x.CreatedAt >= request.FromDate.Value);
        }

        if (request.ToDate.HasValue)
        {
            query = query.Where(
                x => x.CreatedAt <= request.ToDate.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var orders = await query
            .OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResponse<OrderViewModel>
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalCount = totalCount,
            Items = orders
                .Select(x => x.ToViewModel())
                .ToList()
        };
    }
}
