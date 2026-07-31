using Basket.Service.Infrastructure.Data;
using Basket.Service.IntegrationEvents.Events;
using ECommerce.Shared.Infrastructure.EventBus.Abstractions;

namespace Basket.Service.IntegrationEvents.EventHandlers;

internal class OrderCreatedEventHandler: IEventHandler<OrderCreatedEvent>
{
    private readonly IBasketStore _basketStore;

    public OrderCreatedEventHandler(IBasketStore basketStore)
    {
        _basketStore = basketStore;
    }
    
    public Task Handle(OrderCreatedEvent eventMessage)
    {
        _basketStore.DeleteCustomerBasket(eventMessage.CustomerId);
        return Task.CompletedTask;
    }
}