using NotificationService;
using Xunit;

namespace NotificationService.Tests;

public class OrderProcessorTests
{
    [Fact]
    public void CompleteOrder_SendsCorrectMessageToCustomer()
    {
        var mock = new MockNotificationChannel();
        var processor = new OrderProcessor(mock);

        processor.CompleteOrder(new Order(1001, "ali@example.com", 250m));

        var sent = Assert.Single(mock.SentMessages);
        Assert.Equal("ali@example.com", sent.Recipient);
        Assert.Equal("Siparişiniz onaylandı. Sipariş no: 1001, tutar: 250.00 TL", sent.Message);
    }

    [Fact]
    public void CompleteOrder_CalledTwice_SendsTwoMessages()
    {
        var mock = new MockNotificationChannel();
        var processor = new OrderProcessor(mock);

        processor.CompleteOrder(new Order(1, "a@x.com", 10m));
        processor.CompleteOrder(new Order(2, "b@x.com", 20m));

        Assert.Equal(2, mock.SentMessages.Count);
    }

    [Fact]
    public void SwappingChannel_EachChannelReceivesItsOwnMessage()
    {
        var first = new MockNotificationChannel();
        var second = new MockNotificationChannel();

        new OrderProcessor(first).CompleteOrder(new Order(1, "a@x.com", 10m));
        new OrderProcessor(second).CompleteOrder(new Order(2, "+90 555", 20m));

        Assert.Single(first.SentMessages);
        Assert.Single(second.SentMessages);
        Assert.Equal("+90 555", second.SentMessages[0].Recipient);
    }

    [Fact]
    public void Constructor_NullChannel_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new OrderProcessor(null!));
    }

    [Fact]
    public void CompleteOrder_NullOrder_Throws()
    {
        var processor = new OrderProcessor(new MockNotificationChannel());
        Assert.Throws<ArgumentNullException>(() => processor.CompleteOrder(null!));
    }
}