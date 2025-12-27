using MassTransit;
using Shared.Events;
using System.Net.Http.Json;
using System.Text.Json;

namespace EmailService.Consumers;

public class UserRegisteredConsumer : IConsumer<UserRegisteredEvent>
{
    private readonly ILogger<UserRegisteredConsumer> _logger;
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;

    public UserRegisteredConsumer(ILogger<UserRegisteredConsumer> logger, IConfiguration configuration, HttpClient httpClient)
    {
        _logger = logger;
        _configuration = configuration;
        _httpClient = httpClient;
    }

    public async Task Consume(ConsumeContext<UserRegisteredEvent> context)
    {
        _logger.LogInformation("Received UserRegisteredEvent for {Email}", context.Message.Email);

        var apiKey = _configuration["Resend:ApiKey"];
        if (string.IsNullOrEmpty(apiKey))
        {
            _logger.LogError("Resend API Key is missing");
            return;
        }

        var emailRequest = new
        {
            from = "onboarding@resend.dev",
            to = new[] { context.Message.Email },
            subject = "Welcome to Clinic Management!",
            html = $"<p>Hi {context.Message.Username},</p><p>Welcome to our platform! Please verify your email by clicking <a href='{context.Message.ConfirmationLink}'>here</a>.</p>"
        };

        _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);
        
        var response = await _httpClient.PostAsJsonAsync("https://api.resend.com/emails", emailRequest);

        if (response.IsSuccessStatusCode)
        {
            _logger.LogInformation("Email sent successfully to {Email}", context.Message.Email);
        }
        else
        {
            var content = await response.Content.ReadAsStringAsync();
            _logger.LogError("Failed to send email. Status: {StatusCode}, Response: {Response}", response.StatusCode, content);
        }
    }
}
