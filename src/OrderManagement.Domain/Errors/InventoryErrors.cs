using ErrorOr;

namespace OrderManagement.Domain.Errors;

public static class InventoryErrors
{
    public static Error NotFound =>
        Error.NotFound(
            "Inventory.NotFound",
            "Inventory was not found.");

    public static Error InsufficientStock =>
        Error.Conflict(
            "Inventory.InsufficientStock",
            "Insufficient product inventory.");

    public static Error ConcurrencyConflict =>
        Error.Conflict(
            "Inventory.ConcurrencyConflict",
            "Inventory was modified by another operation.");
}