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
                .GroupBy(x => x.ProductId)
                .Select(group => new
                {
                    ProductId = group.Key,
                    Quantity = group.Sum(x => x.Quantity)
                })
                .OrderBy(x => x.ProductId)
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

    public async Task<ErrorOr<List<OrderViewModel>>> BulkCreateAsync(
        BulkCreateOrdersRequest request,
        CancellationToken cancellationToken)
    {
        var customerIds = request.Orders
            .Select(x => x.CustomerId)
            .Distinct()
            .ToList();

        var productIds = request.Orders
            .SelectMany(x => x.Items)
            .Select(x => x.ProductId)
            .Distinct()
            .ToList();

        var customers = await unitOfWork.CustomerRepository
            .Get()
            .Where(x => customerIds.Contains(x.Id))
            .ToListAsync(cancellationToken);

        if (customers.Count != customerIds.Count)
        {
            return CustomerErrors.NotFound;
        }

        var products = await unitOfWork.ProductRepository
            .Get()
            .Where(x => productIds.Contains(x.Id))
            .ToListAsync(cancellationToken);

        if (products.Count != productIds.Count)
        {
            return ProductErrors.NotFound;
        }

        foreach (var product in products)
        {
            if (!product.IsActive)
            {
                return ProductErrors.Inactive;
            }

            if (product.Price < 0)
            {
                return ProductErrors.InvalidPrice;
            }
        }

        var productDictionary = products.ToDictionary(x => x.Id);

        var orders = new List<Order>();

        foreach (var orderRequest in request.Orders)
        {
            var order = new Order(orderRequest.CustomerId);

            foreach (var item in orderRequest.Items)
            {
                var product = productDictionary[item.ProductId];

                var addItemResult = order.AddItem(
                    product.Id,
                    product.Name,
                    product.Price,
                    item.Quantity);

                if (addItemResult.IsError)
                {
                    return addItemResult.Errors;
                }
            }

            orders.Add(order);
        }

        try
        {
            await unitOfWork.ExecuteInTransactionAsync(
                async ct =>
                {
                    await unitOfWork.OrderRepository.BulkInsertAsync(orders, ct);
                },
                cancellationToken);

            return orders
                .Select(x => x.ToViewModel())
                .ToList();
        }
        catch (DbUpdateException)
        {
            return OrderErrors.BulkCreateFailed;
        }
    }

    public async Task<ErrorOr<OrderViewModel>> ConfirmAsync(
        int orderId,
        CancellationToken cancellationToken)
    {
        OrderViewModel? result = null;

        try
        {
            await unitOfWork.ExecuteInTransactionAsync(
                async ct =>
                {
                    var order = await unitOfWork.OrderRepository
                        .Get(asNoTracking: false)
                        .Include(x => x.Items)
                        .FirstOrDefaultAsync(
                            x => x.Id == orderId,
                            ct);

                    if (order is null)
                    {
                        throw new OrderOperationException(
                            OrderErrors.NotFound);
                    }

                    if (order.Status != OrderStatus.Pending)
                    {
                        throw new OrderOperationException(
                            OrderErrors.InvalidStatusTransition);
                    }

                    if (!order.Items.Any())
                    {
                        throw new OrderOperationException(
                            OrderErrors.EmptyOrder);
                    }

                    var groupedItems = order.Items
                        .GroupBy(x => x.ProductId)
                        .Select(x => new
                        {
                            ProductId = x.Key,
                            Quantity = x.Sum(i => i.Quantity)
                        })
                        .ToList();

                    foreach (var item in groupedItems)
                    {
                        var affectedRows = await unitOfWork.InventoryRepository
                            .Get(asNoTracking: false)
                            .Where(x =>
                                x.ProductId == item.ProductId &&
                                x.Quantity >= item.Quantity)
                            .ExecuteUpdateAsync(
                                setters => setters.SetProperty(
                                    x => x.Quantity,
                                    x => x.Quantity - item.Quantity),
                                ct);

                        if (affectedRows == 0)
                        {
                            throw new OrderOperationException(
                                InventoryErrors.InsufficientStock);
                        }
                    }

                    var statusResult =
                        order.ChangeStatus(OrderStatus.Confirmed);

                    if (statusResult.IsError)
                    {
                        throw new OrderOperationException(
                            statusResult.FirstError);
                    }

                    result = order.ToViewModel();
                },
                cancellationToken);
        }
        catch (OrderOperationException exception)
        {
            return exception.Error;
        }
        catch (DbUpdateConcurrencyException)
        {
            return OrderErrors.ConcurrencyConflict;
        }

        return result is null
            ? OrderErrors.ConfirmationFailed
            : result;
    }

    private sealed class OrderOperationException : Exception
    {
        public Error Error { get; }

        public OrderOperationException(Error error)
        {
            Error = error;
        }
    }

    public async Task<ErrorOr<OrderViewModel>> ChangeStatusAsync(
        int orderId,
        OrderStatus newStatus,
        CancellationToken cancellationToken)
    {
        OrderViewModel? result = null;
        if (newStatus == OrderStatus.Confirmed)
        {
            return OrderErrors.InvalidStatusTransition;
        }
        try
        {
            await unitOfWork.ExecuteInTransactionAsync(
                async ct =>
                {
                    var order = await unitOfWork.OrderRepository
                        .Get(asNoTracking: false)
                        .FirstOrDefaultAsync(
                            x => x.Id == orderId,
                            ct);

                    if (order is null)
                    {
                        throw new OrderOperationException(
                            OrderErrors.NotFound);
                    }

                    var statusResult = order.ChangeStatus(newStatus);

                    if (statusResult.IsError)
                    {
                        throw new OrderOperationException(
                            statusResult.FirstError);
                    }

                    result = order.ToViewModel();
                },
                cancellationToken);
        }
        catch (OrderOperationException exception)
        {
            return exception.Error;
        }
        catch (DbUpdateConcurrencyException)
        {
            return OrderErrors.ConcurrencyConflict;
        }

        return result is null
            ? OrderErrors.StatusChangeFailed
            : result;
    }

    public async Task<ErrorOr<Success>> DeleteAsync(
        int orderId,
        CancellationToken cancellationToken)
    {
        try
        {
            await unitOfWork.ExecuteInTransactionAsync(
                async ct =>
                {
                    var order = await unitOfWork.OrderRepository
                        .Get(asNoTracking: false)
                        .FirstOrDefaultAsync(
                            x => x.Id == orderId,
                            ct);

                    if (order is null)
                    {
                        throw new OrderOperationException(
                            OrderErrors.NotFound);
                    }

                    unitOfWork.OrderRepository.Delete(order);
                },
                cancellationToken);

            return Result.Success;
        }
        catch (OrderOperationException exception)
        {
            return exception.Error;
        }
        catch (DbUpdateConcurrencyException)
        {
            return OrderErrors.ConcurrencyConflict;
        }
    }
}
