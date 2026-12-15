using System.Net.Mail;
using System.Text;
using NotificationService;

Console.OutputEncoding = Encoding.UTF8;

var scenarios = new List<(string Name, INotificationChannel Channel, string Recipient)>
{
    ("E-posta (konsol)", new EmailChannel(), "ali@example.com"),
    ("SMS",              new SmsChannel(),   "+90 555 111 22 33"),
    ("Push",             new PushChannel(),  "device-token-42"),
};

Console.Write("Gerçek e-posta da gönderilsin mi? (e/h): ");
if (Console.ReadLine()?.Trim().ToLower() == "e")
{
    Console.Write("Gönderen Gmail adresi: ");
    string user = Console.ReadLine()?.Trim() ?? "";

    //Console.Write("Uygulama şifresi (16 hane, yazarken görünmez): ");
    //string pass = ReadPassword().Replace(" ", "");
    Console.Write("Uygulama şifresi (16 hane, boşluk olabilir): ");
    string pass = (Console.ReadLine() ?? "").Replace(" ", "");
    //
    Console.WriteLine($"(şifre uzunluğu: {pass.Length})");

    Console.Write("Mailin gideceği adres: ");
    string to = Console.ReadLine()?.Trim() ?? "";

    scenarios.Add(("GERÇEK e-posta (SMTP)",
                   new SmtpEmailChannel("smtp.gmail.com", 587, user, pass),
                   to));
}

Console.WriteLine();

int orderId = 1001;
foreach (var (name, channel, recipient) in scenarios)
{
    Console.WriteLine($"--- {name} kanalı ---");
    try
    {
        // OrderProcessor aynı, sadece içine verilen kanal değişiyor
        var processor = new OrderProcessor(channel);
        processor.CompleteOrder(new Order(orderId++, recipient, 250m));
    }/*
    catch (SmtpException ex)
    {
        Console.WriteLine($"Gönderim hatası: {ex.Message}");
    }*/
    catch (SmtpException ex)
    {
        Console.WriteLine($"Gönderim hatası: {ex.Message}");
        Exception? inner = ex.InnerException;
        while (inner != null)
        {
            Console.WriteLine($"  Sebep: {inner.Message}");
            inner = inner.InnerException;
        }
    }
}

// Şifreyi yazarken ekranda göstermez
static string ReadPassword()
{
    var sb = new StringBuilder();
    while (true)
    {
        var key = Console.ReadKey(intercept: true);
        if (key.Key == ConsoleKey.Enter)
        {
            Console.WriteLine();
            break;
        }
        if (key.Key == ConsoleKey.Backspace)
        {
            if (sb.Length > 0) sb.Length--;
        }
        else
        {
            sb.Append(key.KeyChar);
        }
    }
    return sb.ToString();
}