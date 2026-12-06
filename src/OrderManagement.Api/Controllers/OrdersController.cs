using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Api.Extensions;
using OrderManagement.Application.Contracts.Requests.Orders;
using OrderManagement.Application.Features.Services;
using OrderManagement.Domain.Enums;
using System.Security.Claims;

namespace OrderManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orderService;

    public OrdersController(OrderService orderService)
    {
        _orderService = orderService;
    }

    // Create a new order
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateOrderRequest request,
        [FromHeader(Name = "Idempotency-Key")] string idempotencyKey,
        CancellationToken cancellationToken)
    {
        if (!IsAdmin())
        {
            var customerId = GetCurrentUserId();

            if (customerId is null)
                return Unauthorized();

            request.CustomerId = customerId.Value;
        }

        var result = await _orderService.CreateAsync(
            request,
            idempotencyKey,
            cancellationToken);

        return result.ToActionResult(
            this,
            response => CreatedAtAction(
                nameof(GetById),
                new { orderId = response.Id },
                response));
    }

    // Get order details
    [HttpGet("{orderId:int}")]
    public async Task<IActionResult> GetById(
        int orderId,
        CancellationToken cancellationToken)
    {
        var result = await _orderService.GetByIdAsync(
            orderId,
            cancellationToken);

        return result.ToActionResult(
            this,
            response =>
            {
                if (!IsAdmin() &&
                    response.CustomerId != GetCurrentUserId())
                {
                    return Forbid();
                }

                return Ok(response);
            });
    }

    // Search orders
    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] SearchOrdersRequest request,
        CancellationToken cancellationToken)
    {
        if (!IsAdmin())
        {
            var customerId = GetCurrentUserId();

            if (customerId is null)
                return Unauthorized();

            // Users can only search their own orders.
            request.CustomerId = customerId.Value;
        }

        var result = await _orderService.SearchAsync(
            request,
            cancellationToken);

        return result.ToActionResult(this);
    }

    // Bulk create orders - Admin only
    [HttpPost("bulk")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> BulkCreate(
        [FromBody] BulkCreateOrdersRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _orderService.BulkCreateAsync(
            request,
            cancellationToken);

        return result.ToActionResult(this);
    }

    // Confirm order - Admin only
    [HttpPost("{orderId:int}/confirm")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Confirm(
        int orderId,
        CancellationToken cancellationToken)
    {
        var result = await _orderService.ConfirmAsync(
            orderId,
            cancellationToken);

        return result.ToActionResult(this);
    }

    // Change order status - Admin only
    [HttpPatch("{orderId:int}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ChangeStatus(
        int orderId,
        [FromQuery] OrderStatus newStatus,
        CancellationToken cancellationToken)
    {
        var result = await _orderService.ChangeStatusAsync(
            orderId,
            newStatus,
            cancellationToken);

        return result.ToActionResult(this);
    }

    // Delete order - Admin only
    [HttpDelete("{orderId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(
        int orderId,
        CancellationToken cancellationToken)
    {
        var result = await _orderService.DeleteAsync(
            orderId,
            cancellationToken);

        return result.ToActionResult(
            this,
            _ => NoContent());
    }

    private bool IsAdmin()
    {
        return User.IsInRole(UserRole.Admin.ToString());
    }

    private int? GetCurrentUserId()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        return int.TryParse(userId, out var id)
            ? id
            : null;
    }
}