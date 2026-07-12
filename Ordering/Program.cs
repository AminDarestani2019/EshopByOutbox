
using Microsoft.EntityFrameworkCore;
using Ordering.Data;
using Ordering.Endpoints;
using Ordering.Services;
using System.Reflection;
using Shared.Messaging.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.AddServiceDefaults();

builder.Services.AddDbContext<OrderDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("orderdb"));
});

builder.Services.AddScoped<OrderService>();

builder.Services.AddMassTransitWithAssemblies(Assembly.GetExecutingAssembly());

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapDefaultEndpoints();

app.UseMigration();

app.MapOrderEndpoints();

app.Run();