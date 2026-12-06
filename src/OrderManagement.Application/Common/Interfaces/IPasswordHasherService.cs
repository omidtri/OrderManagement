using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Common.Interfaces;

public interface IPasswordHasherService
{
    string HashPassword(Customer customer, string password);

    bool VerifyPassword(Customer customer, string password);
}