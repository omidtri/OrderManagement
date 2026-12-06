using OrderManagement.Domain.Enums;

namespace OrderManagement.Application.ViewModels;

public class AuthenticatedUserViewModel
{
    public int Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public UserRole Role { get; set; }
}