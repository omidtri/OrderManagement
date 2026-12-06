using OrderManagement.Application.ViewModels;

namespace OrderManagement.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    GeneratedJwtToken GenerateToken(AuthenticatedUserViewModel user);
}

public class GeneratedJwtToken
{
    public string AccessToken { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }
}