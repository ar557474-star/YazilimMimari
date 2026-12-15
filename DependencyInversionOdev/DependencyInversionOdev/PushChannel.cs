namespace NotificationService;

public class PushChannel : INotificationChannel
{
    public void Send(string recipient, string message) =>
        Console.WriteLine($"[PUSH] Alıcı: {recipient} | Mesaj: {message}");
}