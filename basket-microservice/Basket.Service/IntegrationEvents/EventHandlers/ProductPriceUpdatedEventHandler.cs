using Basket.Service.Infrastructure.Data;
using Basket.Service.IntegrationEvents.Events;
using Microsoft.Extensions.Caching.Distributed;
using ECommerce.Shared.Infrastructure.EventBus.Abstractions;

namespace Basket.Service.IntegrationEvents.EventHandlers;

internal class ProductPriceUpdatedEventHandler: IEventHandler<ProductPriceUpdatedEvent>
{
    private readonly IDistributedCache _cache;
    private readonly DistributedCacheEntryOptions _cacheEntryOptions;

    public ProductPriceUpdatedEventHandler(IDistributedCache cache)
    {
        _cache = cache;
        _cacheEntryOptions = new DistributedCacheEntryOptions()
        {
            SlidingExpiration = TimeSpan.FromHours(24)
        };
    }
    
    public async Task Handle(ProductPriceUpdatedEvent eventMessage)
    {
        Console.WriteLine($"Product price updated event...");
        var existingProductPrice = await _cache.GetStringAsync(eventMessage.ProductId.ToString());
        if(existingProductPrice is null || !string.Equals(existingProductPrice, eventMessage.NewPrice.ToString()))
        {
            Console.WriteLine($"Updating product price...");
            await _cache.SetStringAsync(eventMessage.ProductId.ToString(), eventMessage.NewPrice.ToString(), _cacheEntryOptions);
        }
    }
}