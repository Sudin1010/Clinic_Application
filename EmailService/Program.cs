/// <summary>
/// EmailService - Handles email sending via RabbitMQ events
/// 
/// FLOW OVERVIEW:
/// 1. User registers/logs in through AuthService
/// 2. AuthService publishes events to RabbitMQ queues:
///    - "user-registered-event-queue" for registrations
///    - "user-logged-in-event-queue" for logins
/// 3. RabbitMqBackgroundWorker listens to these queues
/// 4. When an event is received, email is sent via Resend API
/// 5. Email delivery status is logged
/// 
/// WHERE TO SEE EMAILS:
/// - Check Resend dashboard: https://resend.com/emails (for test/dev emails)
/// - Check application logs for email sending status
/// - In production: Emails are delivered to recipient's inbox
/// - The email address used is the one from the registration/login event
/// </summary>

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Register HttpClientFactory - Required for sending emails via Resend API
// This allows creating HttpClient instances with proper lifecycle management
builder.Services.AddHttpClient();

// Register RabbitMQ Background Worker
// This service continuously listens for registration and login events from RabbitMQ
// and sends emails when events are received
builder.Services.AddHostedService<EmailService.Services.RabbitMqBackgroundWorker>();

var app = builder.Build();

app.MapControllers();

app.Run();
