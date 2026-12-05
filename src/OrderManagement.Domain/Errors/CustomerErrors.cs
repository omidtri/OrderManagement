using ErrorOr;

namespace OrderManagement.Domain.Errors;

public static class CustomerErrors
{
    public static Error NotFound =>
        Error.NotFound(
            "Customer.NotFound",
            "Customer was not found.");

    public static Error InvalidEmail =>
        Error.Validation(
            "Customer.InvalidEmail",
            "Customer email is invalid.");

    public static Error DuplicateEmail =>
        Error.Conflict(
            "Customer.DuplicateEmail",
            "Customer email already exists.");
}