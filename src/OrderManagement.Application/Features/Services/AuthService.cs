using ErrorOr;
using FluentValidation;
using OrderManagement.Application.Common.Interfaces;
using OrderManagement.Application.Contracts.Requests.Authentication;
using OrderManagement.Application.Contracts.Responses.Authentication;
using OrderManagement.Application.Features.Logic;
using System.ComponentModel.DataAnnotations;

namespace OrderManagement.Application.Features.Services;

public class AuthService(
    IAuthLogic authLogic,
    IJwtTokenGenerator jwtTokenGenerator,
    IValidator<LoginRequest> loginValidator)
{
    public async Task<ErrorOr<LoginResponse>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var validationResult = await loginValidator.ValidateAsync(request,cancellationToken);

        if (!validationResult.IsValid)
        {
            return validationResult.Errors
                .Select(x => Error.Validation(
                    "Authentication.Validation",
                    x.ErrorMessage))
                .ToList();
        }

        var result = await authLogic.LoginAsync(request,cancellationToken);

        if (result.IsError)
            return result.Errors;

        var user = result.Value;

        var token = jwtTokenGenerator.GenerateToken(user);

        return new LoginResponse
        {
            AccessToken = token.AccessToken,
            ExpiresAt = token.ExpiresAt,
            UserId = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            Role = user.Role.ToString()
        };
    }
}
