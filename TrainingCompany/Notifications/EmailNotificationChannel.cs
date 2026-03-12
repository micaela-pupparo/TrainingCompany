namespace TrainingCompany.Notifications;

public sealed class EmailNotificationChannel : INotificationChannel
{
    public string ChannelName => "Email";

    public async Task SendAsync(NotificationMessage message, CancellationToken cancellationToken = default)
    {
        await Task.Delay(25, cancellationToken);
        Console.WriteLine($"[NOTIFY:{ChannelName}] To={message.Recipient} Body={message.Body}");
    }
}
