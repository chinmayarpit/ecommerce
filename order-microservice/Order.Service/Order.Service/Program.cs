using Order.Service.Endpoints;
using ECommerce.Shared.Infrastructure.RabbitMq;
using Order.Service.Infrastructure.Data.EntityFramework;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRabbitMqEventBus(builder.Configuration).AddRabbitMqEventPublisher();
builder.Services.AddSqlServerDatastore(builder.Configuration);

var app = builder.Build();

app.RegisterEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
}

app.UseHttpsRedirection();

app.Run();