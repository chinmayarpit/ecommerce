using Basket.Service.Endpoints;
using Basket.Service.Infrastructure.Data;
using Basket.Service.IntegrationEvents.Events;
using ECommerce.Shared.Infrastructure.EventBus;
using ECommerce.Shared.Infrastructure.RabbitMq;
using Basket.Service.Infrastructure.Data.Redis;
using Basket.Service.IntegrationEvents.EventHandlers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRedisCache(builder.Configuration);
builder.Services.AddRabbitMqEventBus(builder.Configuration)
    .AddRabbitMqSubscriberService(builder.Configuration)
    .AddEventHandler<OrderCreatedEvent, OrderCreatedEventHandler>()
    .AddEventHandler<ProductPriceUpdatedEvent, ProductPriceUpdatedEventHandler>();
builder.Services.AddScoped<IBasketStore, RedisBasketStore>();

foreach (var kv in builder.Configuration.AsEnumerable())
{
    Console.WriteLine($"\t{kv.Key}:\t{kv.Value}");
}
Console.WriteLine($"{builder.Environment.EnvironmentName}");

var app = builder.Build();
app.RegisterEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{ }

app.UseHttpsRedirection();

app.Run();