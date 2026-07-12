using Microsoft.AspNetCore.DataProtection;
using StackExchange.Redis;
using WebApp.ApiClients;
using WebApp.Components;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.AddServiceDefaults();

builder.Services.AddHttpClient<YarpApiClient>(client =>
{
    client.BaseAddress = new("http://yarpapigateway:8080");
});

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var redisConfig = builder.Configuration.GetValue<string>("ConnectionStrings:Redis");

if (string.IsNullOrWhiteSpace(redisConfig))
    throw new Exception("Redis config missing");

var redis = ConnectionMultiplexer.Connect(redisConfig);

builder.Services.AddDataProtection()
    .PersistKeysToStackExchangeRedis(redis, "DataProtection-Keys")
    .SetApplicationName("EshopMicroservices");

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapDefaultEndpoints();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
