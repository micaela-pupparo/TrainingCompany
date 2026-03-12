namespace TrainingCompany.Notifications;

public sealed class ConsoleNotificationChannel : INotificationChannel
{
    public string ChannelName => "Console";

    public Task SendAsync(NotificationMessage message, CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"[NOTIFY:{ChannelName}] To={message.Recipient} Body={message.Body}");
        return Task.CompletedTask;
    }
}
