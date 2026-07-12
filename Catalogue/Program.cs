using Catalogue.Data;
using Catalogue.Endpoints;
using Catalogue.Services;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Shared.Messaging.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.AddServiceDefaults();

builder.Services.AddDbContext<CatalogueDbContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("cataloguedb"),
        npgsql =>
        {
            npgsql.EnableRetryOnFailure();
        });
});

builder.Services.AddScoped<ProductService>();

builder.Services.AddMassTransitWithAssemblies(Assembly.GetExecutingAssembly());


var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapDefaultEndpoints();

app.UseMigration();

app.MapProductEndpoints();

app.Run();

