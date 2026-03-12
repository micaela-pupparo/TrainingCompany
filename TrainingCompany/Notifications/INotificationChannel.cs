namespace TrainingCompany.Notifications;

public interface INotificationChannel
{
    string ChannelName { get; }
    Task SendAsync(NotificationMessage message, CancellationToken cancellationToken = default);
}
