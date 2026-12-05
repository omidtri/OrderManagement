using ErrorOr;

namespace OrderManagement.Domain.Errors;

public static class IdempotencyErrors
{
    public static Error DuplicateRequest =>
        Error.Conflict(
            "Idempotency.DuplicateRequest",
            "This request is already being processed.");

    public static Error KeyPayloadMismatch =>
        Error.Conflict(
            "Idempotency.KeyPayloadMismatch",
            "The idempotency key was used with a different request.");

    public static Error InvalidKey =>
        Error.Validation(
            "Idempotency.InvalidKey",
            "Idempotency key is invalid.");
}