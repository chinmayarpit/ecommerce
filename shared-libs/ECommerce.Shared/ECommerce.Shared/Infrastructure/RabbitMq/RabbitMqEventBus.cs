using System.Text.Json;
using ECommerce.Shared.Infrastructure.EventBus;
using ECommerce.Shared.Infrastructure.EventBus.Abstractions;

namespace ECommerce.Shared.Infrastructure.RabbitMq;

public class RabbitMqEventBus: IEventBus
{
    private const string ExchangeName = "ecommerce-exchange";
    private readonly IRabbitMqConnection _rabbitMqConnection;
    
    public RabbitMqEventBus(IRabbitMqConnection rabbitMqConnection)
    {
        _rabbitMqConnection = rabbitMqConnection;
    }
    
    public Task PublishAsync(Event eventMessage)
    {
        var routingKey = eventMessage.GetType().Name;
        using var channel = _rabbitMqConnection.Connection.CreateModel();
        
        channel.ExchangeDeclare(
            exchange: ExchangeName,
            type: "fanout",
            durable: false,
            autoDelete: false,
            arguments: null);

        var body = JsonSerializer.SerializeToUtf8Bytes(eventMessage, eventMessage.GetType());
        
        channel.BasicPublish(
            exchange: ExchangeName,
            routingKey: routingKey,
            mandatory: true,
            basicProperties: null,
            body: body
            );
        return Task.CompletedTask;
    }
}