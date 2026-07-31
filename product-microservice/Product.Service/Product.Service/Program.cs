using ECommerce.Shared.Infrastructure.RabbitMq;
using Product.Service.Endpoints;
using Product.Service.Infrastructure.Data.EntityFramework;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRabbitMqEventBus(builder.Configuration).AddRabbitMqEventPublisher();
builder.Services.AddSqlServerDatastore(builder.Configuration);

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MigrateDatabase();
}
app.RegisterEndpoints();

// Configure the HTTP request pipeline.
app.UseHttpsRedirection();

app.Run();