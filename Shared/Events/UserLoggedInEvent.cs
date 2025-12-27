namespace Shared.Events;

public record UserLoggedInEvent(string Email, DateTime LoginTime);
