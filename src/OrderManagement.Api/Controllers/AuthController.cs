using ErrorOr;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagement.Application.Contracts.Requests.Authentication;
using OrderManagement.Application.Features.Services;

namespace OrderManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class AuthController : ControllerBase
{
    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        [FromServices] AuthService authService,
        CancellationToken cancellationToken)
    {
        var result = await authService.LoginAsync(request,cancellationToken);

        if (result.IsError)
        {
            if (result.Errors.Any(x =>
                    x.Type == ErrorType.Unauthorized))
            {
                return Unauthorized(new
                {
                    Errors = result.Errors
                });
            }

            return BadRequest(new
            {
                Errors = result.Errors
            });
        }

        return Ok(result.Value);
    }
}
