using ErrorOr;
using Microsoft.AspNetCore.Mvc;

namespace OrderManagement.Api.Extensions;

public static class ErrorOrExtensions
{
    public static IActionResult ToActionResult<T>(
        this ErrorOr<T> result,
        ControllerBase controller,
        Func<T, IActionResult>? onSuccess = null)
    {
        if (result.IsError)
        {
            var statusCode = GetStatusCode(result.Errors);

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = GetTitle(statusCode),
                Detail = "One or more errors occurred.",
                Instance = controller.HttpContext.Request.Path
            };

            problem.Extensions["errors"] = result.Errors
                .Select(error => new
                {
                    error.Code,
                    error.Description,
                    Type = error.Type.ToString()
                })
                .ToList();

            return controller.Problem(
                title: problem.Title,
                detail: $"{problem.Detail} : {problem.Extensions}",
                statusCode: problem.Status,
                instance: problem.Instance);
        }

        return onSuccess != null
            ? onSuccess(result.Value)
            : controller.Ok(result.Value);
    }

    private static int GetStatusCode(List<Error> errors)
    {
        if (errors.Any(x => x.Type == ErrorType.Unexpected ||
                            x.Type == ErrorType.Failure))
            return StatusCodes.Status500InternalServerError;

        if (errors.Any(x => x.Type == ErrorType.Conflict))
            return StatusCodes.Status409Conflict;

        if (errors.Any(x => x.Type == ErrorType.Forbidden))
            return StatusCodes.Status403Forbidden;

        if (errors.Any(x => x.Type == ErrorType.Unauthorized))
            return StatusCodes.Status401Unauthorized;

        if (errors.Any(x => x.Type == ErrorType.NotFound))
            return StatusCodes.Status404NotFound;

        return StatusCodes.Status400BadRequest;
    }

    private static string GetTitle(int statusCode)
    {
        return statusCode switch
        {
            StatusCodes.Status400BadRequest => "Bad Request",
            StatusCodes.Status401Unauthorized => "Unauthorized",
            StatusCodes.Status403Forbidden => "Forbidden",
            StatusCodes.Status404NotFound => "Not Found",
            StatusCodes.Status409Conflict => "Conflict",
            StatusCodes.Status500InternalServerError => "Internal Server Error",
            _ => "Error"
        };
    }
}