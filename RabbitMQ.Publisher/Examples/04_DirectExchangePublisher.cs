using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Shared;
using RabbitMQ.Shared.Models;

namespace RabbitMQ.Publisher.Examples;

/// <summary>
/// ????????????????????????????????????????????????????????????????
/// ?? SENARYO 4: DIRECT EXCHANGE (Yönlendirmeli / Routing)
/// ????????????????????????????????????????????????????????????????
/// 
/// Mesajlar RoutingKey'e göre ilgili kuyru?a yönlendirilir.
/// Sadece e?le?en routing key'e sahip kuyruklar mesaj? al?r.
///
///                                routing_key="log.error"
///   Publisher ??? Exchange ?????????????????????????? error-queue ??? Error Consumer
///                    ?
///                    ?         routing_key="log.info"
///                    ??????????????????????????????? info-queue ??? Info Consumer
///
/// ?? Gerçek Hayat Örne?i:
/// - Log sistemi: Error loglar ayr?, Info loglar ayr? kuyru?a
/// - Bildirim sistemi: SMS kuyru?u, Email kuyru?u ayr? ayr?
/// </summary>
public static class DirectExchangePublisher
{
    public static async Task PublishAsync()
    {
        Console.WriteLine("???????????????????????????????????????");
        Console.WriteLine("?? SENARYO 4: Direct Exchange Publisher");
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

        // ??? Direct Exchange Olu?tur ???
        await channel.ExchangeDeclareAsync(
            exchange: RabbitMQConstants.DirectExchangeName,
            type: ExchangeType.Direct,
            durable: true);

        // ??? Kuyruklar Olu?tur ???
        await channel.QueueDeclareAsync(RabbitMQConstants.ErrorQueueName, durable: true, exclusive: false, autoDelete: false);
        await channel.QueueDeclareAsync(RabbitMQConstants.InfoQueueName, durable: true, exclusive: false, autoDelete: false);

        // ??? Kuyruklar? Exchange'e Ba?la (Bind) ???
        // QueueBind: "Bu kuyru?a, bu exchange'den, bu routing key ile gelen mesajlar? yönlendir"
        await channel.QueueBindAsync(
            queue: RabbitMQConstants.ErrorQueueName,
            exchange: RabbitMQConstants.DirectExchangeName,
            routingKey: RabbitMQConstants.ErrorRoutingKey);

        await channel.QueueBindAsync(
            queue: RabbitMQConstants.InfoQueueName,
            exchange: RabbitMQConstants.DirectExchangeName,
            routingKey: RabbitMQConstants.InfoRoutingKey);

        Console.WriteLine($"? '{RabbitMQConstants.DirectExchangeName}' exchange'i haz?r (Direct).");
        Console.WriteLine($"? '{RabbitMQConstants.ErrorQueueName}' ? routing key: '{RabbitMQConstants.ErrorRoutingKey}'");
        Console.WriteLine($"? '{RabbitMQConstants.InfoQueueName}' ? routing key: '{RabbitMQConstants.InfoRoutingKey}'\n");

        // ??? Log Mesajlar? Gönder ???
        var logs = new List<LogMessage>
        {
            new() { Level = "error", Message = "NullReferenceException olu?tu!", Source = "OrderService" },
            new() { Level = "info",  Message = "Kullan?c? giri? yapt?", Source = "AuthService" },
            new() { Level = "error", Message = "Veritaban? ba?lant?s? koptu!", Source = "DbContext" },
            new() { Level = "info",  Message = "Sipari? olu?turuldu: #5001", Source = "OrderService" },
            new() { Level = "info",  Message = "Cache temizlendi", Source = "CacheService" },
            new() { Level = "error", Message = "Timeout: API yan?t vermedi", Source = "PaymentService" },
        };

        foreach (var log in logs)
        {
            var json = JsonSerializer.Serialize(log);
            var body = Encoding.UTF8.GetBytes(json);

            // RoutingKey'e göre farkl? kuyru?a yönlendirilir
            var routingKey = log.Level == "error"
                ? RabbitMQConstants.ErrorRoutingKey
                : RabbitMQConstants.InfoRoutingKey;

            await channel.BasicPublishAsync(
                exchange: RabbitMQConstants.DirectExchangeName,
                routingKey: routingKey,
                body: body);

            var icon = log.Level == "error" ? "??" : "??";
            Console.WriteLine($"{icon} [{routingKey}] {log}");
            await Task.Delay(300);
        }

        Console.WriteLine("\n? Tüm log mesajlar? gönderildi!");
        Console.WriteLine("?? Error loglar ? error-log-queue kuyru?una gitti");
        Console.WriteLine("?? Info loglar  ? info-log-queue kuyru?una gitti");
        Console.WriteLine("?? http://localhost:15672 ? Queues sekmesinden kontrol et!");
    }
}
