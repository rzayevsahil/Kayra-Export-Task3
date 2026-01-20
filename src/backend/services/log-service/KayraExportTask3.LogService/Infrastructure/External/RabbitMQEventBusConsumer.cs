using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using KayraExportTask3.ProductService.Infrastructure.Events;
using KayraExportTask3.LogService.Infrastructure.Events;
using KayraExportTask3.Shared.Common.Extensions;
using KayraExportTask3.Shared.EventBus;

namespace KayraExportTask3.LogService.Infrastructure.External;

public class RabbitMQEventBusConsumer : BackgroundService
{
    private readonly IConfiguration _configuration;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<RabbitMQEventBusConsumer> _logger;
    private IConnection? _connection;
    private IModel? _channel;
    private readonly string _exchangeName;

    public RabbitMQEventBusConsumer(
        IConfiguration configuration,
        IServiceProvider serviceProvider,
        ILogger<RabbitMQEventBusConsumer> logger)
    {
        _configuration = configuration;
        _serviceProvider = serviceProvider;
        _logger = logger;
        var rabbitMQSection = _configuration.GetSection("RabbitMQ");
        _exchangeName = rabbitMQSection["ExchangeName"] ?? "product_events";
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        stoppingToken.ThrowIfCancellationRequested();

        var factory = new ConnectionFactory
        {
            HostName = _configuration["RabbitMQ:HostName"] ?? "localhost",
            Port = int.Parse(_configuration["RabbitMQ:Port"] ?? "5672"),
            UserName = _configuration["RabbitMQ:UserName"] ?? "admin",
            Password = _configuration["RabbitMQ:Password"] ?? "admin123"
        };

        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();

        _channel.ExchangeDeclare(exchange: _exchangeName, type: ExchangeType.Topic, durable: true);

        // Subscribe to ProductCreatedEvent
        var productCreatedQueue = _channel.QueueDeclare().QueueName;
        _channel.QueueBind(queue: productCreatedQueue, exchange: _exchangeName, routingKey: "productCreatedEvent");
        var productCreatedConsumer = new EventingBasicConsumer(_channel);
        productCreatedConsumer.Received += async (model, ea) =>
        {
            await ProcessMessageAsync<ProductCreatedEvent, ProductCreatedEventHandler>(ea, stoppingToken);
        };
        _channel.BasicConsume(queue: productCreatedQueue, autoAck: true, consumer: productCreatedConsumer);

        // Subscribe to ProductUpdatedEvent
        var productUpdatedQueue = _channel.QueueDeclare().QueueName;
        _channel.QueueBind(queue: productUpdatedQueue, exchange: _exchangeName, routingKey: "productUpdatedEvent");
        var productUpdatedConsumer = new EventingBasicConsumer(_channel);
        productUpdatedConsumer.Received += async (model, ea) =>
        {
            await ProcessMessageAsync<ProductUpdatedEvent, ProductUpdatedEventHandler>(ea, stoppingToken);
        };
        _channel.BasicConsume(queue: productUpdatedQueue, autoAck: true, consumer: productUpdatedConsumer);

        // Subscribe to ProductDeletedEvent
        var productDeletedQueue = _channel.QueueDeclare().QueueName;
        _channel.QueueBind(queue: productDeletedQueue, exchange: _exchangeName, routingKey: "productDeletedEvent");
        var productDeletedConsumer = new EventingBasicConsumer(_channel);
        productDeletedConsumer.Received += async (model, ea) =>
        {
            await ProcessMessageAsync<ProductDeletedEvent, ProductDeletedEventHandler>(ea, stoppingToken);
        };
        _channel.BasicConsume(queue: productDeletedQueue, autoAck: true, consumer: productDeletedConsumer);

        _logger.LogInformation("RabbitMQ Event Bus Consumer started and listening for events");

        return Task.CompletedTask;
    }

    private async Task ProcessMessageAsync<TEvent, THandler>(BasicDeliverEventArgs ea, CancellationToken cancellationToken)
        where TEvent : class, IEvent
        where THandler : class, IEventHandler<TEvent>
    {
        try
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);
            var @event = JsonSerializer.Deserialize<TEvent>(message, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (@event != null)
            {
                using var scope = _serviceProvider.CreateScope();
                var handler = scope.ServiceProvider.GetRequiredService<THandler>();
                await handler.HandleAsync(@event, cancellationToken);
                _logger.LogInformation("Event processed successfully: {EventType}", typeof(TEvent).Name);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing message: {Message}", ex.Message);
        }
    }

    public override void Dispose()
    {
        _channel?.Close();
        _channel?.Dispose();
        _connection?.Close();
        _connection?.Dispose();
        base.Dispose();
    }
}
