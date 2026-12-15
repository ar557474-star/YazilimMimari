namespace NotificationService;

public class SmsChannel : INotificationChannel
{
    public void Send(string recipient, string message) =>
        Console.WriteLine($"[SMS] Alıcı: {recipient} | Mesaj: {message}");
}