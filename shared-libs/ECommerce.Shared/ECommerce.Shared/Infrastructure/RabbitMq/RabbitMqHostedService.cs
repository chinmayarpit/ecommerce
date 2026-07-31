using System.Text;
using System.Text.Json;
using ECommerce.Shared.Infrastructure.EventBus;
using ECommerce.Shared.Infrastructure.EventBus.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using RabbitMQ.Client.Events;

namespace ECommerce.Shared.Infrastructure.RabbitMq;

public class RabbitMqHostedService: IHostedService
{
    private const string ExchangeName = "ecommerce-exchange";
    private readonly IServiceProvider _serviceProvider;
    private readonly EventHandlerRegistration _handlerRegistration;
    private readonly EventBusOptions _eventBusOptions;

    public RabbitMqHostedService(IServiceProvider serviceProvider, IOptions<EventHandlerRegistration> handlerRegistration,
        IOptions<EventBusOptions> eventBusOptions)
    {
        _serviceProvider = serviceProvider;
        _handlerRegistration = handlerRegistration.Value;
        _eventBusOptions = eventBusOptions.Value;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        var startConsumer = Task.Factory.StartNew(() =>
        {
            var rabbitMqConnection = _serviceProvider.GetRequiredService<IRabbitMqConnection>();
            var channel = rabbitMqConnection.Connection.CreateModel();
            
            channel.ExchangeDeclare(
                exchange: ExchangeName,
                type: "fanout",
                durable: false,
                autoDelete: false,
                arguments: null);
            
            channel.QueueDeclare(
                queue: _eventBusOptions.QueueName,
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null);
            
            var consumer = new EventingBasicConsumer(channel);
            consumer.Received += OnMessageReceived;

            channel.BasicConsume(
                queue: _eventBusOptions.QueueName,
                autoAck: true,
                consumerTag: string.Empty,
                noLocal: false,
                exclusive: false,
                arguments: null,
                consumer: consumer);
            
            foreach (var (eventName, _) in _handlerRegistration.EventTypes)
            {
                channel.QueueBind(
                    queue: _eventBusOptions.QueueName,
                    exchange: ExchangeName,
                    routingKey: eventName,
                    arguments: null);
            }
        },
            TaskCreationOptions.LongRunning);
        
        if(startConsumer.Exception is not null)
            Console.WriteLine(startConsumer.Exception);
        
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    private void OnMessageReceived(object? sender, BasicDeliverEventArgs eventArgs)
    {
        var eventName = eventArgs.RoutingKey;
        var message = Encoding.UTF8.GetString(eventArgs.Body.Span);
        using var scope = _serviceProvider.CreateScope();
        
        if (!_handlerRegistration.EventTypes.TryGetValue(eventName, out var eventType))
        {
            return;
        }

        var eventDeserialized = JsonSerializer.Deserialize(message, eventType) as Event;
        foreach (var handler in scope.ServiceProvider.GetKeyedServices<IEventHandler>(eventType))
        {
            handler.Handle(eventDeserialized);
        }
    }
}