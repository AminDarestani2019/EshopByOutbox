using Basket.ApiClients;
using Basket.Data;
using Basket.Data.Processors;
using Basket.Endpoints;
using Basket.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using System.Reflection;
using Shared.Messaging.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.AddServiceDefaults();

builder.Services.AddDbContext<BasketDbContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("basketdb"),
        npgsql => npgsql.EnableRetryOnFailure());
});

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("cache");
});

builder.Services.AddHybridCache(options =>
{
    options.DefaultEntryOptions = new HybridCacheEntryOptions
    {
        Expiration = TimeSpan.FromMinutes(5),
        LocalCacheExpiration = TimeSpan.FromMinutes(1),
        Flags = HybridCacheEntryFlags.DisableLocalCache
    };
});

builder.Services.AddScoped<BasketService>();

builder.Services.AddHttpClient<CatalogueApiClient>(client =>
{
    client.BaseAddress = new(builder.Configuration["Services:Catalogue"]!);
});

builder.Services.AddMassTransitWithAssemblies(Assembly.GetExecutingAssembly());

builder.Services.AddHostedService<OutboxProcessor>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapDefaultEndpoints();

app.UseMigration();

app.MapBasketEndpoints();

app.Run();
