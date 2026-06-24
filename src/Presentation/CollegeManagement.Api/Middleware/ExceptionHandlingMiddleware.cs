using CollegeManagement.Application.Common.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CollegeManagement.Api.Middleware;

/// <summary>
/// Translates known Application exceptions into RFC7807 problem-details responses,
/// keeping controllers free of try/catch boilerplate.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await WriteProblemAsync(context, ex);
        }
    }

    private async Task WriteProblemAsync(HttpContext context, Exception ex)
    {
        var (status, title, detail, errors) = ex switch
        {
            ValidationException ve => (
                StatusCodes.Status400BadRequest,
                "Validation failed",
                (string?)null,
                ve.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())),
            AuthenticationException ae => (StatusCodes.Status401Unauthorized, "Unauthorized", ae.Message, null),
            NotFoundException ne => (StatusCodes.Status404NotFound, "Not found", ne.Message, null),
            ConflictException ce => (StatusCodes.Status409Conflict, "Conflict", ce.Message, null),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred", null, null)
        };

        if (status == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(ex, "Unhandled exception");
        }

        context.Response.StatusCode = status;

        if (errors is not null)
        {
            var problem = new ValidationProblemDetails(errors) { Status = status, Title = title };
            await context.Response.WriteAsJsonAsync(problem);
        }
        else
        {
            var problem = new ProblemDetails { Status = status, Title = title, Detail = detail };
            await context.Response.WriteAsJsonAsync(problem);
        }
    }
}
