using Grpc.Core;
using Grpc.Core.Interceptors;

namespace Library.Service.Grpc.Interceptors;

public class ExceptionHandlingInterceptor : Interceptor
{
    private readonly ILogger<ExceptionHandlingInterceptor> _logger;

    public ExceptionHandlingInterceptor(
        ILogger<ExceptionHandlingInterceptor> logger)
    {
        _logger = logger;
    }

    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
        TRequest request,
        ServerCallContext context,
        UnaryServerMethod<TRequest, TResponse> continuation)
    {
        try
        {
            return await continuation(request, context);
        }
        catch (RpcException)
        {
            throw;
        }
        catch (OperationCanceledException)
            when (context.CancellationToken.IsCancellationRequested)
        {
            throw new RpcException(new Status(
                StatusCode.Cancelled,
                "The request was cancelled."));
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(
                "Invalid gRPC request for {Method}: {Message}",
                context.Method,
                ex.Message);

            throw new RpcException(new Status(
                StatusCode.InvalidArgument,
                ex.Message));
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogInformation(
                "Resource not found for {Method}: {Message}",
                context.Method,
                ex.Message);

            throw new RpcException(new Status(
                StatusCode.NotFound,
                ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unexpected error while executing {Method}",
                context.Method);

            throw new RpcException(new Status(
                StatusCode.Internal,
                "An unexpected error occurred."));
        }
    }
}
