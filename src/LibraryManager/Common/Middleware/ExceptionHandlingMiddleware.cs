using System;
using System.Diagnostics;
using System.Threading.Tasks;
using LibraryManager.Common.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManager.Common.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (InvalidInputException exception)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;

            await context.Response.WriteAsJsonAsync(CreateProblemDetails(
                context,
                StatusCodes.Status400BadRequest,
                title: "Invalid request.",
                detail: exception.Message,
                type: "https://datatracker.ietf.org/doc/html/rfc9110#section-15.5.1"));
        }
        catch (ResourceConflictException exception)
        {
            context.Response.StatusCode = StatusCodes.Status409Conflict;

            await context.Response.WriteAsJsonAsync(CreateProblemDetails(
                context,
                StatusCodes.Status409Conflict,
                title: "Conflict.",
                detail: exception.Message,
                type: "https://datatracker.ietf.org/doc/html/rfc9110#section-15.5.10"));
        }
        catch (Exception)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            await context.Response.WriteAsJsonAsync(CreateProblemDetails(
                context,
                StatusCodes.Status500InternalServerError,
                title: "An unexpected error occurred.",
                detail: "",
                type: "https://datatracker.ietf.org/doc/html/rfc9110#section-15.6.1"));
        }
    }

    private static ProblemDetails CreateProblemDetails(
        HttpContext context,
        int statusCode,
        string title,
        string detail,
        string type)
    {
        var problemDetails = new ProblemDetails
        {
            Type = type,
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        problemDetails.Extensions["traceId"] =
            Activity.Current?.Id ?? context.TraceIdentifier;

        return problemDetails;
    }
}
