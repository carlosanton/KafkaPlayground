namespace Notifications.Application;

public sealed record NotificationDto(Guid Id, Guid OrderId, string Recipient, string Status);
