namespace StockTicker.Application.Dtos;

/// <summary>
/// Data Transfer Object for stock price updates.
/// </summary>
public class StockUpdateDto
{
    public string Symbol { get; set; } = string.Empty;
    public double Price { get; set; }
    public double Change { get; set; }
    public double ChangePercent { get; set; }
    public DateTime Timestamp { get; set; }
    public int Volume { get; set; }
}

