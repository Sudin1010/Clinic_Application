using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using Shared.Events;
using System.Net.Http.Json;

namespace EmailService.Services;

public class RabbitMqBackgroundWorker : BackgroundService
{
    private readonly IConfiguration _configuration;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<RabbitMqBackgroundWorker> _logger;
    private IConnection? _connection;
    private IChannel? _channel;

    // IMPORTANT: Must match the Producer's Exchange Name
    private const string ExchangeName = "auth_events";

    public RabbitMqBackgroundWorker(
        IConfiguration configuration,
        IServiceScopeFactory scopeFactory,
        ILogger<RabbitMqBackgroundWorker> logger)
    {
        _configuration = configuration;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    private async Task InitializeRabbitMqAsync()
    {
        try
        {
            var factory = new ConnectionFactory
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest",
                Port = 5672
            };

            _connection = await factory.CreateConnectionAsync();
            _channel = await _connection.CreateChannelAsync();

            // 1. Declare Exchange (Idempotent - ensures it exists)
            await _channel.ExchangeDeclareAsync(ExchangeName, ExchangeType.Direct, durable: true);

            _logger.LogInformation("RabbitMQ Consumer connected and Exchange declared.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize RabbitMQ Consumer");
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await InitializeRabbitMqAsync();

        if (_channel == null) return;

        stoppingToken.ThrowIfCancellationRequested();

        // ==========================================
        // 1. REGISTER EVENT CONSUMER
        // ==========================================
        string registerQueue = "user-registered-event-queue";

        // FIX: Durable must be TRUE to match AuthService
        await _channel.QueueDeclareAsync(registerQueue, durable: true, exclusive: false, autoDelete: false);

        // FIX: Bind the queue to the exchange
        await _channel.QueueBindAsync(registerQueue, ExchangeName, "user.registered");

        var consumerRegister = new AsyncEventingBasicConsumer(_channel);
        consumerRegister.ReceivedAsync += async (sender, ea) =>
        {
            var json = Encoding.UTF8.GetString(ea.Body.ToArray());
            _logger.LogInformation($"Received Registration Event: {json}");
            await HandleRegistration(json);
            await _channel.BasicAckAsync(ea.DeliveryTag, false);
        };

        await _channel.BasicConsumeAsync(registerQueue, autoAck: false, consumerRegister);
        _logger.LogInformation("Listening on queue: " + registerQueue);

        // ==========================================
        // 2. LOGIN EVENT CONSUMER
        // ==========================================
        string loginQueue = "user-logged-in-event-queue";

        // FIX: Durable must be TRUE
        await _channel.QueueDeclareAsync(loginQueue, durable: true, exclusive: false, autoDelete: false);

        // FIX: Bind the queue
        await _channel.QueueBindAsync(loginQueue, ExchangeName, "user.logged.in");

        var consumerLogin = new AsyncEventingBasicConsumer(_channel);
        consumerLogin.ReceivedAsync += async (sender, ea) =>
        {
            var json = Encoding.UTF8.GetString(ea.Body.ToArray());
            _logger.LogInformation($"Received Login Event: {json}");
            await HandleLogin(json);
            await _channel.BasicAckAsync(ea.DeliveryTag, false);
        };

        await _channel.BasicConsumeAsync(loginQueue, autoAck: false, consumerLogin);
        _logger.LogInformation("Listening on queue: " + loginQueue);
    }

    private async Task HandleRegistration(string message)
    {
        // (Keep your existing logic exactly as it is)
        try
        {
            var evt = JsonSerializer.Deserialize<UserRegisteredEvent>(message);
            if (evt == null) return;

            using var scope = _scopeFactory.CreateScope();
            var apiKey = _configuration["Resend:ApiKey"];

            if (string.IsNullOrEmpty(apiKey))
            {
                _logger.LogError("Resend API Key missing");
                return;
            }

            var httpFactory = scope.ServiceProvider.GetRequiredService<IHttpClientFactory>();
            var http = httpFactory.CreateClient();
            http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

            var emailRequest = new
            {
                from = "onboarding@resend.dev",
                to = new[] { evt.Email },
                subject = "Welcome!",
                html = $"<p>Hello {evt.Username}, verify <a href='{evt.ConfirmationLink}'>here</a></p>"
            };

            var res = await http.PostAsJsonAsync("https://api.resend.com/emails", emailRequest);
            if (res.IsSuccessStatusCode)
                _logger.LogInformation($"Email sent to {evt.Email}");
            else
                _logger.LogError($"Email failed: {await res.Content.ReadAsStringAsync()}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Registration handler error");
        }
    }

    private async Task HandleLogin(string message)
    {
        // (Keep your existing logic exactly as it is)
        try
        {
            var evt = JsonSerializer.Deserialize<UserLoggedInEvent>(message);
            if (evt == null) return;

            using var scope = _scopeFactory.CreateScope();
            var apiKey = _configuration["Resend:ApiKey"];
            var httpFactory = scope.ServiceProvider.GetRequiredService<IHttpClientFactory>();
            var http = httpFactory.CreateClient();
            http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

            var emailRequest = new
            {
                from = "onboarding@resend.dev",
                to = new[] { evt.Email },
                subject = "Security Alert",
                html = $"<p>Login detected at {evt.LoginTime}</p>"
            };

            var res = await http.PostAsJsonAsync("https://api.resend.com/emails", emailRequest);
            if (res.IsSuccessStatusCode) _logger.LogInformation($"Login Alert sent to {evt.Email}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Login handler error");
        }
    }

    public override void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
        base.Dispose();
    }
}