namespace Shared.Events;

public record UserRegisteredEvent(string Email, string Username, string ConfirmationLink);
