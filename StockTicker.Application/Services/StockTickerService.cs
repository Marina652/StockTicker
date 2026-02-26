using Microsoft.Extensions.Logging;
using StockTicker.Application.Dtos;
using StockTicker.Application.Interfaces;
using StockTicker.Domain.Interfaces;

namespace StockTicker.Application.Services;

/// <summary>
/// Application service for stock ticker operations.
/// Follows Single Responsibility Principle (SRP) and Dependency Inversion Principle (DIP).
/// </summary>
public class StockTickerService(
    IStockPriceGenerator priceGenerator,
    ILogger<StockTickerService> logger) : IStockTickerService
{
    private readonly IStockPriceGenerator _priceGenerator = priceGenerator ?? throw new ArgumentNullException(nameof(priceGenerator));
    private readonly ILogger<StockTickerService> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    public async IAsyncEnumerable<StockUpdateDto> SubscribeToStockUpdatesAsync(
        IEnumerable<string> symbols,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var symbolsList = symbols.ToList();
        var stocksToTrack = symbolsList.Any()
            ? symbolsList
            : _priceGenerator.GetAvailableSymbols().ToList();

        if (!stocksToTrack.Any())
        {
            _logger.LogWarning("No stocks available to track");
            yield break;
        }

        _logger.LogInformation("Starting stock updates subscription for {Count} symbols", stocksToTrack.Count);

        var random = new Random();

        while (!cancellationToken.IsCancellationRequested)
        {
            foreach (var symbol in stocksToTrack)
            {
                if (cancellationToken.IsCancellationRequested)
                    yield break;

                var stock = _priceGenerator.GenerateUpdate(symbol);
                var update = new StockUpdateDto
                {
                    Symbol = stock.Symbol,
                    Price = stock.Price,
                    Change = stock.Change,
                    ChangePercent = stock.ChangePercent,
                    Timestamp = stock.LastUpdated,
                    Volume = stock.Volume
                };

                yield return update;
            }

            // Random delay between 1-2 seconds
            var delay = TimeSpan.FromMilliseconds(1000 + random.Next(1000));
            await Task.Delay(delay, cancellationToken);
        }
    }
}

