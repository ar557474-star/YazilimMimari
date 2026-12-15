namespace NotificationService;

public class EmailChannel : INotificationChannel
{
    public void Send(string recipient, string message) =>
        Console.WriteLine($"[EMAIL] Alıcı: {recipient} | Mesaj: {message}");
}