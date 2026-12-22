namespace Notifications.Domain;

public sealed record Notification(Guid Id, Guid OrderId, string Recipient, NotificationStatus Status);
