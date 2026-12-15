using System.Globalization;

namespace NotificationService;

public class OrderProcessor
{
    private readonly INotificationChannel _channel;

    // Constructor injection: bağımlılık dışarıdan verilir, içeride new yok
    public OrderProcessor(INotificationChannel channel)
    {
        _channel = channel ?? throw new ArgumentNullException(nameof(channel));
    }

    public void CompleteOrder(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        // (burada siparişi tamamlama iş mantığı olurdu)

        string total = order.Total.ToString("F2", CultureInfo.InvariantCulture);
        string message = $"Siparişiniz onaylandı. Sipariş no: {order.Id}, tutar: {total} TL";
        _channel.Send(order.Recipient, message);
    }
}