namespace ECommerce.Shared.Infrastructure.EventBus.Abstractions;

public interface IEventHandler<in TEvent>: IEventHandler where TEvent: Event
{
    Task Handle(TEvent eventMessage);
    Task IEventHandler.Handle(Event eventMessage) => Handle((TEvent)eventMessage);
}

public interface IEventHandler
{
    Task Handle(Event eventMessage);
}