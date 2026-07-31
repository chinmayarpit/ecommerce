using Microsoft.EntityFrameworkCore;

namespace Product.Service.Infrastructure.Data.EntityFramework;

internal static class ProductContextSeed
{
    public static void MigrateDatabase(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        using var productContext = scope.ServiceProvider.GetRequiredService<ProductContext>();
        productContext.Database.Migrate();
    }
}