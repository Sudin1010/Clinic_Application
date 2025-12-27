using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;
using System;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AuthService.Services
{
    public class RabbitMqPublisher : IDisposable
    {
        private readonly ILogger<RabbitMqPublisher> _logger;
        private IConnection? _connection;
        private IChannel? _channel;
        private const string ExchangeName = "auth_events";
        private readonly ConnectionFactory _factory;

        // Lock to ensure we only initialize connection once
        private readonly SemaphoreSlim _initLock = new SemaphoreSlim(1, 1);

        public RabbitMqPublisher(ILogger<RabbitMqPublisher> logger)
        {
            _logger = logger;

            // Setup the factory, but don't connect yet (constructors can't be async)
            _factory = new ConnectionFactory
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest",
                Port = 5672
            };
        }

        private async Task EnsureInitializedAsync()
        {
            if (_channel != null && _channel.IsOpen) return;

            await _initLock.WaitAsync();
            try
            {
                if (_channel != null && _channel.IsOpen) return;

                // 1. Create Connection Async
                _connection = await _factory.CreateConnectionAsync();

                // 2. Create Channel Async
                _channel = await _connection.CreateChannelAsync();

                // 3. Declare Exchange Async
                await _channel.ExchangeDeclareAsync(
                    exchange: ExchangeName,
                    type: ExchangeType.Direct,
                    durable: true
                );

                _logger.LogInformation("RabbitMQ exchange initialized: {ExchangeName}", ExchangeName);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Could not connect to RabbitMQ");
                throw;
            }
            finally
            {
                _initLock.Release();
            }
        }

        public virtual async Task PublishAsync<T>(T message, string routingKey)
        {
            try
            {
                // Ensure connection is ready before publishing
                await EnsureInitializedAsync();

                var json = JsonSerializer.Serialize(message);
                var body = Encoding.UTF8.GetBytes(json);

                var props = new BasicProperties
                {
                    ContentType = "application/json",
                    Persistent = true
                };

                // RabbitMQ 7.x BasicPublishAsync
                if (_channel != null)
                {
                    await _channel.BasicPublishAsync(
                        exchange: ExchangeName,
                        routingKey: routingKey,
                        mandatory: false,
                        basicProperties: props,
                        body: body,
                        cancellationToken: CancellationToken.None
                    );

                    // In 7.x, awaiting BasicPublishAsync ensures the write to the socket.
                    // 'WaitForConfirms' is removed. If you need strict publisher confirms, 
                    // you must enable them on the channel and handle the Acks, 
                    // but usually await is sufficient for general cases.

                    _logger.LogInformation("Message published: {Message}", json);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while publishing to RabbitMQ");
                throw;
            }
        }

        public virtual async Task BindQueueAsync(string queueName, string routingKey)
        {
            await EnsureInitializedAsync();

            if (_channel != null)
            {
                await _channel.QueueDeclareAsync(
                    queue: queueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false
                );

                await _channel.QueueBindAsync(
                    queue: queueName,
                    exchange: ExchangeName,
                    routingKey: routingKey
                );

                _logger.LogInformation("Queue {Queue} bound to {Exchange} with {Key}", queueName, ExchangeName, routingKey);
            }
        }

        public void Dispose()
        {
            _channel?.Dispose();
            _connection?.Dispose();
            _initLock?.Dispose();
        }
    }
}