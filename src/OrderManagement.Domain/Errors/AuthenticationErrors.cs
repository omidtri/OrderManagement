using ErrorOr;

namespace OrderManagement.Domain.Errors;

public static class AuthenticationErrors
{
    public static Error InvalidCredentials =>
        Error.Unauthorized(
            "Authentication.InvalidCredentials",
            "Email or password is incorrect.");
}