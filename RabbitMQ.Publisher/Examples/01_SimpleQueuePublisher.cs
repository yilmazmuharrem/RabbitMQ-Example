using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Shared;
using RabbitMQ.Shared.Models;

namespace RabbitMQ.Publisher.Examples;

/// <summary>
/// ????????????????????????????????????????????????????????????????
/// ?? SENARYO 1: SIMPLE QUEUE (Basit Kuyruk)
/// ????????????????????????????????????????????????????????????????
/// 
/// En temel RabbitMQ kullan?m?. Nas?l çal???r:
/// 
///   Publisher ??? Queue ??? Consumer
///   (Gönderen)   (Kuyruk)   (Alan)
///
/// Ad?mlar:
/// 1. RabbitMQ'ya ba?lan (Connection)
/// 2. Kanal (Channel) aç
/// 3. Kuyruk olu?tur (QueueDeclare)
/// 4. Mesaj? byte[] olarak gönder (BasicPublish)
///
/// ?? Default Exchange: Bo? string ("") ile belirtilir.
///    RoutingKey olarak kuyruk ad? verilir, mesaj do?rudan o kuyru?a gider.
/// </summary>
public static class SimpleQueuePublisher
{
    public static async Task PublishAsync()
    {
        Console.WriteLine("???????????????????????????????????????");
        Console.WriteLine("?? SENARYO 1: Simple Queue Publisher");
        Console.WriteLine("???????????????????????????????????????\n");

        // ??? ADIM 1: Connection Factory olu?tur ???
        // ConnectionFactory, RabbitMQ'ya ba?lant? ayarlar?n? tutar.
        // Docker ile aya?a kald?rd???n RabbitMQ'nun bilgileri burada.
        var factory = new ConnectionFactory
        {
            HostName = RabbitMQConstants.HostName,
            Port = RabbitMQConstants.Port,
            UserName = RabbitMQConstants.UserName,
            Password = RabbitMQConstants.Password
        };

        // ??? ADIM 2: Ba?lant? ve Kanal Aç ???
        // Connection: TCP ba?lant?s? (a??r, bir tane yeter)
        // Channel: Hafif sanal ba?lant? (her i?lem için ayr? kanal aç?labilir)
        await using var connection = await factory.CreateConnectionAsync();
        await using var channel = await connection.CreateChannelAsync();

        // ??? ADIM 3: Kuyruk Tan?mla ???
        // QueueDeclare: Kuyruk yoksa olu?turur, varsa mevcut olan? kullan?r.
        // durable: true ? RabbitMQ restart olursa kuyruk kaybolmaz
        // exclusive: false ? Birden fazla consumer ba?lanabilir
        // autoDelete: false ? Son consumer ayr?l?nca kuyruk silinmez
        await channel.QueueDeclareAsync(
            queue: RabbitMQConstants.SimpleQueueName,
            durable: true,
            exclusive: false,
            autoDelete: false);

        Console.WriteLine($"? '{RabbitMQConstants.SimpleQueueName}' kuyru?u haz?r.\n");

        // ??? ADIM 4: Mesaj Gönder ???
        var order = new OrderCreatedEvent
        {
            OrderId = 1001,
            CustomerName = "Muharrem Y?lmaz",
            TotalAmount = 299.99m
        };

        // Mesaj? JSON'a çevirip byte dizisine dönü?türüyoruz
        // Çünkü RabbitMQ sadece byte[] ta??r, ne gönderdi?ini bilmez.
        var messageBody = JsonSerializer.Serialize(order);
        var body = Encoding.UTF8.GetBytes(messageBody);

        // BasicPublish ile mesaj? gönder
        // exchange: "" ? Default exchange (mesaj do?rudan queue'ya gider)
        // routingKey: Kuyruk ad?
        await channel.BasicPublishAsync(
            exchange: "",
            routingKey: RabbitMQConstants.SimpleQueueName,
            body: body);

        Console.WriteLine($"?? Mesaj gönderildi: {order}");
        Console.WriteLine($"?? JSON: {messageBody}\n");

        // Birkaç mesaj daha gönderelim
        for (int i = 2; i <= 5; i++)
        {
            var newOrder = new OrderCreatedEvent
            {
                OrderId = 1000 + i,
                CustomerName = $"Mü?teri {i}",
                TotalAmount = 50m * i
            };

            var json = JsonSerializer.Serialize(newOrder);
            await channel.BasicPublishAsync(
                exchange: "",
                routingKey: RabbitMQConstants.SimpleQueueName,
                body: Encoding.UTF8.GetBytes(json));

            Console.WriteLine($"?? Mesaj gönderildi: {newOrder}");
            await Task.Delay(500); // Yar?m saniye bekle (gözlemlemek için)
        }

        Console.WriteLine("\n? Tüm mesajlar gönderildi!");
        Console.WriteLine("?? http://localhost:15672 adresinden Queues sekmesinde mesajlar? görebilirsin.");
    }
}
