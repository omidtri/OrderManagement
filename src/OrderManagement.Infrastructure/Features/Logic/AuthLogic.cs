using ErrorOr;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Application.Common.Interfaces;
using OrderManagement.Application.Contracts.Requests.Authentication;
using OrderManagement.Application.Features.Logic;
using OrderManagement.Application.ViewModels;
using OrderManagement.Domain.Errors;
using OrderManagement.Infrastructure.Persistence.UnitOfWork;

namespace OrderManagement.Infrastructure.Features.Logic;

public class AuthLogic(
    UnitOfWork unitOfWork,
    IPasswordHasherService passwordHasherService) : IAuthLogic
{
    public async Task<ErrorOr<AuthenticatedUserViewModel>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();

        var customer = await unitOfWork.CustomerRepository
            .Get()
            .FirstOrDefaultAsync(
                x => x.Email == email,
                cancellationToken);

        if (customer is null ||
            string.IsNullOrWhiteSpace(customer.PasswordHash) ||
            !passwordHasherService.VerifyPassword(customer, request.Password))
        {
            return AuthenticationErrors.InvalidCredentials;
        }

        return new AuthenticatedUserViewModel
        {
            Id = customer.Id,
            Email = customer.Email,
            FullName = $"{customer.FirstName} {customer.LastName}",
            Role = customer.Role
        };
    }
}