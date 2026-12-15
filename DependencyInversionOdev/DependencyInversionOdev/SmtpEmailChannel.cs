using System.Net;
using System.Net.Mail;
using System.Text;

namespace NotificationService;

// Gerçek e-posta gönderen kanal (SMTP ile).
// INotificationChannel'ı uyguladığı için OrderProcessor bunu diğer kanallardan ayırt etmez.
public class SmtpEmailChannel : INotificationChannel
{
    private readonly string _host;
    private readonly int _port;
    private readonly string _user;
    private readonly string _password;

    public SmtpEmailChannel(string host, int port, string user, string password)
    {
        _host = host;
        _port = port;
        _user = user;
        _password = password;
    }

    public void Send(string recipient, string message)
    {
        using var client = new SmtpClient(_host, _port)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(_user, _password)
        };

        using var mail = new MailMessage(_user, recipient)
        {
            Subject = "Sipariş Bildirimi",
            Body = message,
            SubjectEncoding = Encoding.UTF8,
            BodyEncoding = Encoding.UTF8
        };

        client.Send(mail);
        Console.WriteLine($"[SMTP] Gerçek e-posta gönderildi -> {recipient}");
    }
}