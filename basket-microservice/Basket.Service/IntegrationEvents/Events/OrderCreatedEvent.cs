using ECommerce.Shared.Infrastructure.EventBus;

namespace Basket.Service.IntegrationEvents.Events;

public record OrderCreatedEvent(string CustomerId) : Event;
