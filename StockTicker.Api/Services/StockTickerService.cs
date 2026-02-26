using Grpc.Core;
using StockTicker.Application.Interfaces;
using static StockTicker.Api.StockTickerService;

namespace StockTicker.Api.Services;

/// <summary>
/// gRPC service implementation for stock ticker.
/// This is the Presentation layer that handles gRPC communication.
/// </summary>
public class StockTickerService(
    IStockTickerService stockTickerService,
    ILogger<StockTickerService> logger) : StockTickerServiceBase
{
    private readonly IStockTickerService _stockTickerService = stockTickerService ?? throw new ArgumentNullException(nameof(stockTickerService));
    private readonly ILogger<StockTickerService> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    public override async Task SubscribeToStockUpdates(
        StockSubscriptionRequest request,
        IServerStreamWriter<StockUpdate> responseStream,
        ServerCallContext context)
    {
        if (request.Symbols.Count == 0)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "No symbols specified"));
        }

        _logger.LogInformation(
            "Client subscribed to stock updates. Symbols: {Symbols}",
            string.Join(", ", request.Symbols));

        var symbols = request.Symbols.ToList();
        var cancellationToken = context.CancellationToken;

        try
        {
            await foreach (var update in _stockTickerService.SubscribeToStockUpdatesAsync(
                symbols,
                cancellationToken))
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    _logger.LogInformation("Client cancelled subscription");
                    break;
                }

                var grpcUpdate = new StockUpdate
                {
                    Symbol = update.Symbol,
                    Price = update.Price,
                    Change = update.Change,
                    ChangePercent = update.ChangePercent,
                    Timestamp = ((DateTimeOffset)update.Timestamp).ToUnixTimeMilliseconds(),
                    Volume = update.Volume
                };

                await responseStream.WriteAsync(grpcUpdate);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("Stock updates stream cancelled");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in stock updates stream");
            throw;
        }
    }
}

