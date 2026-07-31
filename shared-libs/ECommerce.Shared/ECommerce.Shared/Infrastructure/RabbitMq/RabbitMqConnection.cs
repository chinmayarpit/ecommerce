using RabbitMQ.Client;

namespace ECommerce.Shared.Infrastructure.RabbitMq;

public class RabbitMqConnection: IDisposable, IRabbitMqConnection
{
    private IConnection? _connection;
    public IConnection Connection => _connection!;
    private readonly RabbitMqOptions _options;
    public RabbitMqConnection(RabbitMqOptions options)
    {
        _options = options;
        InitializeConnection();
    }
    private void InitializeConnection()
    {
        var factory = new ConnectionFactory()
        {
            HostName = _options.HostName
        };
        _connection = factory.CreateConnection();
    }
    public void Dispose()
    {
        Connection?.Dispose();
    }
}