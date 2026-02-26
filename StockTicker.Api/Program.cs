using StockTicker.Api.Services;
using StockTicker.Application.Interfaces;
using StockTicker.Application.Services;
using StockTicker.Domain.Interfaces;
using StockTicker.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddGrpc();

// Register application services (following Dependency Injection and Clean Architecture)
builder.Services.AddScoped<IStockTickerService, StockTicker.Application.Services.StockTickerService>();

// Register infrastructure services
builder.Services.AddSingleton<IStockPriceGenerator, StockPriceGenerator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<StockTicker.Api.Services.StockTickerService>();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();
