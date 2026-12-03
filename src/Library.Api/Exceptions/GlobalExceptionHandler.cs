using System;
using System.Diagnostics;
using Grpc.Core;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Exceptions;

/// <summary>
/// application and remote service exceptions into standardized HTTP error responses.
/// </summary>
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IProblemDetailsService _problemDetailsService;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IProblemDetailsService problemDetailsService)
    {
        _logger = logger;
        _problemDetailsService = problemDetailsService;
    }


    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (httpContext.RequestAborted.IsCancellationRequested)
        {
            return false;
        }

        var (statusCode, title, detail) = MapException(exception);

        if (statusCode >= 500)
        {
            _logger.LogError(
                exception,
                "Request failed with status {StatusCode} for {Path}",
                statusCode,
                httpContext.Request.Path);
        }
        else
        {
            _logger.LogWarning(
                "Request failed with status {StatusCode} for {Path}",
                statusCode,
                httpContext.Request.Path);
        }

        httpContext.Response.StatusCode = statusCode;

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        problemDetails.Extensions["traceId"] =
            Activity.Current?.Id ?? httpContext.TraceIdentifier;

        return await _problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetails
            });
    }

    private static (int StatusCode, string Title, string Detail) MapException(Exception exception)
    {
        if (exception is RpcException rpcException)
        {
            return rpcException.StatusCode switch
            {
                StatusCode.InvalidArgument => (
                    StatusCodes.Status400BadRequest,
                    "Bad Request",
                    rpcException.Status.Detail),

                StatusCode.NotFound => (
                    StatusCodes.Status404NotFound,
                    "Not Found",
                    rpcException.Status.Detail),

                StatusCode.AlreadyExists or
                StatusCode.FailedPrecondition => (
                    StatusCodes.Status409Conflict,
                    "Conflict",
                    "The request conflicts with the current resource state."),

                StatusCode.Unavailable => (
                    StatusCodes.Status503ServiceUnavailable,
                    "Service Unavailable",
                    "The library analytics service is temporarily unavailable."),

                StatusCode.DeadlineExceeded => (
                    StatusCodes.Status504GatewayTimeout,
                    "Gateway Timeout",
                    "The library analytics service did not respond in time."),

                StatusCode.Unimplemented => (
                    StatusCodes.Status501NotImplemented,
                    "Not Implemented",
                    "The requested operation is not supported."),

                _ => (
                    StatusCodes.Status500InternalServerError,
                    "Internal Server Error",
                    "An unexpected error occurred.")
            };
        }

        return (
            StatusCodes.Status500InternalServerError,
            "Internal Server Error",
            "An unexpected error occurred.");
    }
}
