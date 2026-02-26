using StockTicker.Domain.Entities;

namespace StockTicker.Domain.Interfaces;

/// <summary>
/// Interface for generating stock price updates.
/// Follows Interface Segregation Principle (ISP) from SOLID.
/// </summary>
public interface IStockPriceGenerator
{
    /// <summary>
    /// Generates a new price update for a stock symbol.
    /// </summary>
    /// <param name="symbol">The stock symbol to generate an update for.</param>
    /// <returns>A stock entity with updated price information.</returns>
    Stock GenerateUpdate(string symbol);

    /// <summary>
    /// Gets all available stock symbols.
    /// </summary>
    /// <returns>A collection of stock symbols.</returns>
    IEnumerable<string> GetAvailableSymbols();
}

