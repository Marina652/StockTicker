using Grpc.Core;
using Grpc.Core.Interceptors;
using Microsoft.Extensions.Logging;

namespace StockTicker.Client;

public class LoggingInterceptor(ILogger<LoggingInterceptor> logger) : Interceptor
{
    private readonly ILogger<LoggingInterceptor> _logger = logger;

    public override AsyncServerStreamingCall<TResponse> AsyncServerStreamingCall<TRequest, TResponse>(
        TRequest request,
        ClientInterceptorContext<TRequest, TResponse> context,
        AsyncServerStreamingCallContinuation<TRequest, TResponse> continuation)
        where TRequest : class
        where TResponse : class
    {
        _logger.LogInformation("gRPC call: {Method} | Request: {@Request}", context.Method.FullName, request);
        var call = continuation(request, context);
        return new AsyncServerStreamingCall<TResponse>(
            call.ResponseStream,
            call.ResponseHeadersAsync,
            call.GetStatus,
            call.GetTrailers,
            call.Dispose);
    }
}

