using Microsoft.EntityFrameworkCore;

namespace Product.Service.Infrastructure.Data.EntityFramework;

public static class EntityFrameworkExtensions
{
    public static void AddSqlServerDatastore(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ProductContext>(options => 
            options.UseSqlServer(configuration.GetConnectionString("Default")));
        services.AddScoped<IProductStore, ProductContext>();
    }
}