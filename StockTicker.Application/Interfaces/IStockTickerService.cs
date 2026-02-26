using StockTicker.Application.Dtos;

namespace StockTicker.Application.Interfaces;

/// <summary>
/// Application service interface for stock ticker operations.
/// Follows Dependency Inversion Principle (DIP) from SOLID.
/// </summary>
public interface IStockTickerService
{
    /// <summary>
    /// Subscribes to stock updates for the specified symbols.
    /// If no symbols are provided, subscribes to all available stocks.
    /// </summary>
    /// <param name="symbols">Collection of stock symbols to subscribe to.</param>
    /// <param name="cancellationToken">Cancellation token to stop the stream.</param>
    /// <returns>An async enumerable of stock updates.</returns>
    IAsyncEnumerable<StockUpdateDto> SubscribeToStockUpdatesAsync(
        IEnumerable<string> symbols,
        CancellationToken cancellationToken = default);
}

