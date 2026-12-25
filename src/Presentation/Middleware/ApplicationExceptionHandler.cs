using Api.Application.Users.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Api.Presentation.Middleware;

public class ApplicationExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken
    )
    {
        var (status, title) = exception switch
        {
            DuplicateUserNameException => (
                StatusCodes.Status409Conflict,
                "ユーザー名が重複しています"
            ),
            UserNotFoundException => (StatusCodes.Status404NotFound, "ユーザーが見つかりません"),
            ArgumentException => (StatusCodes.Status400BadRequest, "入力値が不正です"),
            _ => (0, string.Empty),
        };

        if (status == 0)
        {
            return false;
        }

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(
            new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = exception.Message,
            },
            cancellationToken
        );
        return true;
    }
}
