using Grpc.Core;
using Grpc.Net.ClientFactory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StockTicker.Api;

namespace StockTicker.Client;

class Program
{
    private const string ServerAddress = "http://localhost:5000";

    static async Task Main(string[] args)
    {
        var host = Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                services.AddLogging(configure => configure.AddConsole());
                services.AddSingleton<LoggingInterceptor>();
                services.AddGrpcClient<StockTickerService.StockTickerServiceClient>(o =>
                {
                    o.Address = new Uri(ServerAddress);
                })
                .AddInterceptor<LoggingInterceptor>();
                services.AddTransient<StockTickerClientApp>();
            })
            .Build();

        var app = host.Services.GetRequiredService<StockTickerClientApp>();
        await app.RunAsync(args);
    }

}

public class StockTickerClientApp
{
    private readonly StockTickerService.StockTickerServiceClient _client;

    public StockTickerClientApp(StockTickerService.StockTickerServiceClient client)
    {
        _client = client;
    }

    private static readonly string[] DefaultSymbols =
    [
        "AAPL", "MSFT", "GOOGL", "AMZN", "TSLA",
        "META", "NVDA", "NFLX", "AMD", "INTC"
    ];

    public async Task RunAsync(string[] args)
    {
        Console.WriteLine("Stock Ticker Client");
        Console.WriteLine("===================");
        Console.WriteLine();

        var symbols = ParseSymbols(args);
        if (!symbols.Any())
        {
            symbols = DefaultSymbols.ToList();
            Console.WriteLine("No symbols specified. Subscribing to all available stocks.");
        }
        else
        {
            Console.WriteLine($"Subscribing to updates for: {string.Join(", ", symbols)}");
        }

        Console.WriteLine();
        Console.WriteLine("Press Ctrl+C to stop...");
        Console.WriteLine();

        var request = new StockSubscriptionRequest();
        request.Symbols.AddRange(symbols);

        using var call = _client.SubscribeToStockUpdates(request);

        var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (sender, e) =>
        {
            e.Cancel = true;
            cts.Cancel();
        };

        try
        {
            await foreach (var update in call.ResponseStream.ReadAllAsync(cts.Token))
            {
                DisplayStockUpdate(update);
            }
        }
        catch (RpcException ex) when (ex.StatusCode == StatusCode.Cancelled)
        {
            Console.WriteLine("Stream cancelled.");
        }
        catch (RpcException ex)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"gRPC error: {ex.StatusCode} - {ex.Message}");
            Console.ResetColor();
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Stream cancelled.");
        }

        Console.WriteLine("Press Enter to exit...");
        Console.ReadLine();
    }

    private static List<string> ParseSymbols(string[] args)
    {
        var symbols = new List<string>();

        if (args.Length > 0)
        {
            foreach (var arg in args)
            {
                if (!string.IsNullOrWhiteSpace(arg))
                {
                    symbols.Add(arg.ToUpperInvariant());
                }
            }
        }

        return symbols;
    }

    private static void DisplayStockUpdate(StockUpdate update)
    {
        var timestamp = DateTimeOffset.FromUnixTimeMilliseconds(update.Timestamp).LocalDateTime;
        var changeColor = update.Change >= 0 ? ConsoleColor.Green : ConsoleColor.Red;
        var changeSymbol = update.Change >= 0 ? "+" : "";

        Console.Write($"[{timestamp:HH:mm:ss}] ");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write($"{update.Symbol,-6}");
        Console.ResetColor();
        Console.Write($" | Price: ${update.Price:F2} | ");
        Console.ForegroundColor = changeColor;
        Console.Write($"{changeSymbol}{update.Change:F2} ({changeSymbol}{update.ChangePercent:F2}%)");
        Console.ResetColor();
        Console.WriteLine($" | Volume: {update.Volume:N0}");
    }
}

