using System.Text;
using System.Text.Json;
using KayraExportTask3.Shared.Common.Extensions;
using KayraExportTask3.Shared.EventBus;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;

namespace KayraExportTask3.ProductService.Infrastructure.External;

public class RabbitMQEventBus : IEventBus, IDisposable
{
    private readonly IConfiguration _configuration;
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly string _exchangeName;

    public RabbitMQEventBus(IConfiguration configuration)
    {
        _configuration = configuration;
        var rabbitMQSection = _configuration.GetSection("RabbitMQ");
        var hostName = rabbitMQSection["HostName"] ?? "localhost";
        var port = int.Parse(rabbitMQSection["Port"] ?? "5672");
        var userName = rabbitMQSection["UserName"] ?? "guest";
        var password = rabbitMQSection["Password"] ?? "guest";
        _exchangeName = rabbitMQSection["ExchangeName"] ?? "product_events";

        var factory = new ConnectionFactory
        {
            HostName = hostName,
            Port = port,
            UserName = userName,
            Password = password
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        _channel.ExchangeDeclare(exchange: _exchangeName, type: ExchangeType.Topic, durable: true);
    }

    public Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default) where T : class, IEvent
    {
        var eventName = typeof(T).Name;
        var routingKey = eventName.ToCamelCase();

        var message = JsonSerializer.Serialize(@event);
        var body = Encoding.UTF8.GetBytes(message);

        var properties = _channel.CreateBasicProperties();
        properties.Persistent = true;
        properties.MessageId = @event.Id.ToString();
        properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        properties.Type = eventName;

        _channel.BasicPublish(
            exchange: _exchangeName,
            routingKey: routingKey,
            basicProperties: properties,
            body: body);

        return Task.CompletedTask;
    }

    public void Subscribe<T, TH>() where T : class, IEvent where TH : class, IEventHandler<T>
    {
        // For this service, we only publish events, not subscribe
        // Subscription logic would be implemented in the consumer service (Log Service)
        throw new NotImplementedException("This service only publishes events");
    }

    public void Unsubscribe<T, TH>() where T : class, IEvent where TH : class, IEventHandler<T>
    {
        throw new NotImplementedException("This service only publishes events");
    }

    public void Dispose()
    {
        _channel?.Close();
        _channel?.Dispose();
        _connection?.Close();
        _connection?.Dispose();
    }
}
