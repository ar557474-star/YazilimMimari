namespace NotificationService;

public interface INotificationChannel
{
    void Send(string recipient, string message);
}