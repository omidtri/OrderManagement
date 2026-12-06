using OrderManagement.Domain.Enums;

namespace OrderManagement.Domain.Entities;

public class Customer : BaseEntity<int>
{
    public string FirstName { get; private set; } = null!;

    public string LastName { get; private set; } = null!;

    public string Email { get; private set; } = null!;

    public string PhoneNumber { get; private set; } = null!;

    public string PasswordHash { get; private set; } = string.Empty;

    public UserRole Role { get; private set; }

    private readonly List<Order> _orders = [];

    public IReadOnlyCollection<Order> Orders => _orders.AsReadOnly();

    private Customer()
    {
    }

    public Customer(
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        UserRole role = UserRole.User)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        Role = role;
    }

    public void SetPasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash cannot be empty.");

        PasswordHash = passwordHash;
    }
}