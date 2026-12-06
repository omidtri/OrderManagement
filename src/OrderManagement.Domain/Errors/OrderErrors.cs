using ErrorOr;

namespace OrderManagement.Domain.Errors;

public static class OrderErrors
{
    public static Error NotFound =>
        Error.NotFound(
            "Order.NotFound",
            "Order was not found.");

    public static Error InvalidStatusTransition =>
        Error.Validation(
            "Order.InvalidStatusTransition",
            "Order status transition is not allowed.");

    public static Error CannotModifyNonPendingOrder =>
        Error.Conflict(
            "Order.CannotModify",
            "Only pending orders can be modified.");

    public static Error InvalidQuantity =>
        Error.Validation(
            "Order.InvalidQuantity",
            "Quantity must be greater than zero.");

    public static Error InvalidPrice =>
        Error.Validation(
            "Order.InvalidPrice",
            "Price cannot be negative.");

    public static Error ItemNotFound =>
        Error.NotFound(
            "Order.ItemNotFound",
            "Order item was not found.");

    public static Error EmptyOrder =>
        Error.Validation(
            "Order.EmptyOrder",
            "An order must contain at least one item.");

    public static Error ConcurrencyConflict =>
        Error.Conflict(
            "Order.ConcurrencyConflict",
            "Order was modified by another operation.");


    public static Error ConfirmationFailed =>
        Error.Failure(
            "Order.ConfirmationFailed",
            "Order confirmation failed.");

    public static Error StatusChangeFailed =>
        Error.Failure(
            "Order.StatusChangeFailed",
            "Changing order status failed.");

    public static Error BulkCreateFailed =>
        Error.Failure(
            "Order.BulkCreateFailed",
            "Bulk order creation failed.");
}