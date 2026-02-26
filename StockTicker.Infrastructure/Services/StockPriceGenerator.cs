using Microsoft.Extensions.Logging;
using StockTicker.Domain.Entities;
using StockTicker.Domain.Interfaces;

namespace StockTicker.Infrastructure.Services;

/// <summary>
/// Infrastructure service for generating simulated stock price updates.
/// Follows Single Responsibility Principle (SRP).
/// </summary>
public class StockPriceGenerator : IStockPriceGenerator
{
    private readonly Dictionary<string, Stock> _stocks;
    private readonly Random _random;
    private readonly ILogger<StockPriceGenerator> _logger;

    private static readonly string[] DefaultSymbols =
    [
        "AAPL", "MSFT", "GOOGL", "AMZN", "TSLA",
        "META", "NVDA", "NFLX", "AMD", "INTC"
    ];

    public StockPriceGenerator(ILogger<StockPriceGenerator> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _random = new Random();
        _stocks = InitializeStocks();
    }

    public Stock GenerateUpdate(string symbol)
    {
        if (!_stocks.TryGetValue(symbol, out var stock))
        {
            _logger.LogWarning("Symbol {Symbol} not found, creating new stock", symbol);
            stock = CreateNewStock(symbol);
            _stocks[symbol] = stock;
        }

        // Update price with random change (-5% to +5%)
        stock.PreviousPrice = stock.Price;
        var changePercent = (_random.NextDouble() - 0.5) * 0.1; // -5% to +5%
        stock.Price = Math.Max(0.01, stock.Price * (1 + changePercent));
        stock.Volume = _random.Next(1000, 100000);
        stock.LastUpdated = DateTime.UtcNow;

        return stock;
    }

    public IEnumerable<string> GetAvailableSymbols()
    {
        return _stocks.Keys;
    }

    private Dictionary<string, Stock> InitializeStocks()
    {
        var stocks = new Dictionary<string, Stock>();
        foreach (var symbol in DefaultSymbols)
        {
            stocks[symbol] = CreateNewStock(symbol);
        }
        return stocks;
    }

    private Stock CreateNewStock(string symbol)
    {
        // Generate a random initial price between $10 and $500
        var basePrice = _random.NextDouble() * 490 + 10;
        return new Stock
        {
            Symbol = symbol,
            Price = basePrice,
            PreviousPrice = basePrice,
            Volume = _random.Next(1000, 100000),
            LastUpdated = DateTime.UtcNow
        };
    }
}

