using ECommerce.Shared.Infrastructure.EventBus;

namespace Basket.Service.IntegrationEvents.Events;

public record ProductPriceUpdatedEvent(int ProductId, decimal NewPrice): Event;