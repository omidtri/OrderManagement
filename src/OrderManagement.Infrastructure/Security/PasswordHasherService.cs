using Microsoft.AspNetCore.Identity;
using OrderManagement.Application.Common.Interfaces;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Infrastructure.Security;

public class PasswordHasherService : IPasswordHasherService
{
    private readonly PasswordHasher<Customer> _passwordHasher;

    public PasswordHasherService()
    {
        _passwordHasher = new PasswordHasher<Customer>();
    }

    public string HashPassword(Customer customer, string password)
    {
        return _passwordHasher.HashPassword(customer, password);
    }

    public bool VerifyPassword(Customer customer, string password)
    {
        var result = _passwordHasher.VerifyHashedPassword(
            customer,
            customer.PasswordHash,
            password);

        return result == PasswordVerificationResult.Success ||
               result == PasswordVerificationResult.SuccessRehashNeeded;
    }

}