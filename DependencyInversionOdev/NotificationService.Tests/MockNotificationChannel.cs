using NotificationService;

namespace NotificationService.Tests;

public class MockNotificationChannel : INotificationChannel
{
    public List<(string Recipient, string Message)> SentMessages { get; } = new();

    public void Send(string recipient, string message) =>
        SentMessages.Add((recipient, message));
}