using ErrorOr;
using OrderManagement.Application.Contracts.Requests.Authentication;
using OrderManagement.Application.ViewModels;

namespace OrderManagement.Application.Features.Logic;

public interface IAuthLogic
{
    Task<ErrorOr<AuthenticatedUserViewModel>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken);
}