namespace Basket.Service.Infrastructure.Data.Redis;

public static class RedisExtensions
{
    public static void AddRedisCache(this IServiceCollection services, IConfiguration configuration)
    {
        var redisOptions = new RedisOptions();
        configuration.GetSection(RedisOptions.RedisSectionName).Bind(redisOptions);
        Console.WriteLine($"Redis Options: {redisOptions.Configuration}");
        
        services.AddStackExchangeRedisCache(options => options.Configuration = redisOptions.Configuration);
    }
}