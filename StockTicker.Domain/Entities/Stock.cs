namespace StockTicker.Domain.Entities;

/// <summary>
/// Represents a stock entity with its current price information.
/// </summary>
public class Stock
{
    public string Symbol { get; set; } = string.Empty;
    public double Price { get; set; }
    public double PreviousPrice { get; set; }
    public int Volume { get; set; }
    public DateTime LastUpdated { get; set; }

    public double Change => Price - PreviousPrice;
    public double ChangePercent => PreviousPrice != 0 
        ? (Change / PreviousPrice) * 100 
        : 0;
}

