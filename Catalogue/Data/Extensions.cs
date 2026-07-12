using Microsoft.EntityFrameworkCore;

namespace Catalogue.Data;

public static class Extensions
{
    public static void UseMigration(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<CatalogueDbContext>();

        context.Database.Migrate();
        DataSeeder.Seed(context);
    }
}
