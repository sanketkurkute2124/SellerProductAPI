using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SellerProductAPI.Common.Exceptions;

namespace SellerProductAPI.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var problem = new ProblemDetails
        {
            Instance = context.Request.Path
        };

        switch (exception)
        {
            case ApiException apiEx:
                problem.Status = apiEx.StatusCode;
                problem.Title = apiEx.Message;
                if (apiEx.Errors is not null)
                {
                    problem.Extensions["errors"] = apiEx.Errors;
                }
                _logger.LogWarning(exception, "Handled API exception: {Message}", apiEx.Message);
                break;

            case UnauthorizedAccessException:
                problem.Status = (int)HttpStatusCode.Unauthorized;
                problem.Title = "You are not authorized to perform this action.";
                _logger.LogWarning(exception, "Unauthorized access attempt.");
                break;

            case DbUpdateException:
                problem.Status = (int)HttpStatusCode.Conflict;
                problem.Title = "A database error occurred while saving changes.";
                _logger.LogError(exception, "Database update error.");
                break;

            default:
                problem.Status = (int)HttpStatusCode.InternalServerError;
                problem.Title = "An unexpected error occurred. Please try again later.";
                _logger.LogError(exception, "Unhandled exception.");
                break;
        }

        if (_env.IsDevelopment() && exception is not ApiException)
        {
            problem.Detail = exception.ToString();
        }

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = problem.Status ?? (int)HttpStatusCode.InternalServerError;

        var json = JsonSerializer.Serialize(problem, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
