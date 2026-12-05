using ErrorOr;

namespace OrderManagement.Domain.Errors;

public static class ProductErrors
{
    public static Error NotFound =>
        Error.NotFound(
            "Product.NotFound",
            "Product was not found.");

    public static Error Inactive =>
        Error.Validation(
            "Product.Inactive",
            "Product is inactive.");

    public static Error InvalidPrice =>
        Error.Validation(
            "Product.InvalidPrice",
            "Product price must be greater than or equal to zero.");
}