using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Shared;
using RabbitMQ.Shared.Models;

namespace RabbitMQ.Consumer.Examples;

/// <summary>
/// ????????????????????????????????????????????????????????????????
/// ?? SENARYO 1: SIMPLE QUEUE CONSUMER (Basit Kuyruk Dinleyici)
/// ????????????????????????????????????????????????????????????????
/// 
/// Publisher'?n gönderdi?i mesajlar? dinler ve i?ler.
/// 
/// ?? Önemli Kavram - Acknowledgment (ACK):
/// - AutoAck=true  ? Mesaj al?nd???nda otomatik onaylan?r (basit ama riskli)
/// - AutoAck=false ? Sen manual olarak ACK gönderirsin (güvenli)
///   
///   Neden manual ACK?
///   ? Mesaj? ald?n ama i?lerken hata oldu. AutoAck=true ise mesaj kaybolur!
///   ? Manual ACK'te hata olursa mesaj kuyru?a geri döner (requeue).
/// </summary>
public static class SimpleQueueConsumer
{
    public static async Task ConsumeAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("???????????????????????????????????????");
        Console.WriteLine("?? SENARYO 1: Simple Queue Consumer");
        Console.WriteLine("???????????????????????????????????????\n");

        var factory = new ConnectionFactory
        {
            HostName = RabbitMQConstants.HostName,
            Port = RabbitMQConstants.Port,
            UserName = RabbitMQConstants.UserName,
            Password = RabbitMQConstants.Password
        };

        await using var connection = await factory.CreateConnectionAsync(cancellationToken);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);

        // Kuyruk tan?mla (Publisher zaten olu?turmu? olabilir ama
        // consumer taraf?nda da declare etmek best practice'tir.
        // Kuyruk zaten varsa bu ça?r? bir ?ey yapmaz.)
        await channel.QueueDeclareAsync(
            queue: RabbitMQConstants.SimpleQueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: cancellationToken);

        Console.WriteLine($"?? '{RabbitMQConstants.SimpleQueueName}' kuyru?u dinleniyor...");
        Console.WriteLine("?? Publisher'dan mesaj gönder, burada göreceksin.\n");

        // ??? AsyncEventingBasicConsumer ???
        // RabbitMQ.Client 7.x'te async consumer kullan?l?r.
        // Mesaj geldi?inde ReceivedAsync eventi tetiklenir.
        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (sender, ea) =>
        {
            // Mesaj?n body'sini byte[] ? string'e çevir
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            // JSON'dan objeye dönü?tür
            var order = JsonSerializer.Deserialize<OrderCreatedEvent>(message);

            Console.WriteLine($"?? Mesaj al?nd?: {order}");

            // ??? Manual ACK ???
            // Mesaj? ba?ar?yla i?ledik, RabbitMQ'ya "bu mesaj? kuyruktan sil" diyoruz.
            // multiple: false ? Sadece bu mesaj? onayla
            await channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
            Console.WriteLine($"   ? ACK gönderildi (DeliveryTag: {ea.DeliveryTag})\n");
        };

        // ??? Kuyru?u Dinlemeye Ba?la ???
        // autoAck: false ? Manual ACK kullanaca??z (güvenli yol)
        await channel.BasicConsumeAsync(
            queue: RabbitMQConstants.SimpleQueueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: cancellationToken);

        Console.WriteLine("? Mesaj bekleniyor... (Ç?kmak için Ctrl+C)\n");

        // Consumer sürekli dinlemeye devam etsin
        await Task.Delay(Timeout.Infinite, cancellationToken);
    }
}
