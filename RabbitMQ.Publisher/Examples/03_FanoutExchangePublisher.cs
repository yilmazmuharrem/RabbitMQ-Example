using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Shared;
using RabbitMQ.Shared.Models;

namespace RabbitMQ.Publisher.Examples;

/// <summary>
/// ????????????????????????????????????????????????????????????????
/// ?? SENARYO 3: FANOUT EXCHANGE (Broadcast / Yay?n)
/// ????????????????????????????????????????????????????????????????
/// 
/// Exchange'e gelen mesaj, ba?l? olan TÜM kuyruklara kopyalan?r.
/// RoutingKey önemsizdir, her kuyru?a ayn? mesaj gider.
///
///                          ???? Queue A ??? Consumer A (Email Servisi)
///   Publisher ??? Exchange ??? Queue B ??? Consumer B (SMS Servisi)
///                          ???? Queue C ??? Consumer C (Push Notification)
///
/// ?? Gerçek Hayat Örne?i:
/// - Sipari? olu?turuldu ? E-posta gönder + Stok güncelle + Log tut
/// - Kullan?c? kaydoldu ? Ho?geldin maili + Analitik + CRM güncelle
///
/// ?? Exchange Tipleri:
/// - Fanout: Tüm kuyruklara gönder (bu örnek)
/// - Direct: RoutingKey'e göre yönlendir (Senaryo 4)
/// - Topic: Pattern matching ile yönlendir (geli?mi?)
/// - Headers: Header bilgisine göre yönlendir (nadir kullan?l?r)
/// </summary>
public static class FanoutExchangePublisher
{
    public static async Task PublishAsync()
    {
        Console.WriteLine("???????????????????????????????????????");
        Console.WriteLine("?? SENARYO 3: Fanout Exchange Publisher");
        Console.WriteLine("???????????????????????????????????????\n");

        var factory = new ConnectionFactory
        {
            HostName = RabbitMQConstants.HostName,
            Port = RabbitMQConstants.Port,
            UserName = RabbitMQConstants.UserName,
            Password = RabbitMQConstants.Password
        };

        await using var connection = await factory.CreateConnectionAsync();
        await using var channel = await connection.CreateChannelAsync();

        // ??? Exchange Olu?tur ???
        // ExchangeDeclare: Exchange yoksa olu?turur, varsa mevcut olan? kullan?r.
        // type: "fanout" ? Mesaj? tüm ba?l? kuyruklara kopyalar
        // durable: true ? RabbitMQ restart olursa exchange kaybolmaz
        await channel.ExchangeDeclareAsync(
            exchange: RabbitMQConstants.FanoutExchangeName,
            type: ExchangeType.Fanout,
            durable: true);

        Console.WriteLine($"? '{RabbitMQConstants.FanoutExchangeName}' exchange'i haz?r (Fanout).");
        Console.WriteLine("?? Bildirim mesajlar? gönderiliyor...\n");

        // Fanout'ta routingKey önemsiz ama yine de bo? string veririz
        var notifications = new[]
        {
            "?? Yeni sipari? olu?turuldu: #5001",
            "?? Ödeme al?nd?: 599.99 TL",
            "?? Kargo gönderildi: Takip No: TR123456",
            "? Mü?teri de?erlendirmesi: 5 y?ld?z"
        };

        foreach (var notification in notifications)
        {
            var body = Encoding.UTF8.GetBytes(notification);

            // routingKey bo? ? Fanout exchange routingKey'i yok sayar
            await channel.BasicPublishAsync(
                exchange: RabbitMQConstants.FanoutExchangeName,
                routingKey: "",
                body: body);

            Console.WriteLine($"?? Bildirim yay?nland?: {notification}");
            await Task.Delay(500);
        }

        Console.WriteLine("\n? Tüm bildirimler yay?nland?!");
        Console.WriteLine("?? Fanout Exchange tüm ba?l? kuyruklara ayn? mesaj? gönderir.");
        Console.WriteLine("?? Consumer taraf?nda her servis kendi kuyru?unu olu?turur ve exchange'e ba?lar.");
    }
}
