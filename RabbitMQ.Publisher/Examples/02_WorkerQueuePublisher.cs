using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Shared;
using RabbitMQ.Shared.Models;

namespace RabbitMQ.Publisher.Examples;

/// <summary>
/// ????????????????????????????????????????????????????????????????
/// ?? SENARYO 2: WORKER QUEUE (?? Da??t?m? / Competing Consumers)
/// ????????????????????????????????????????????????????????????????
/// 
/// Ayn? kuyru?u birden fazla consumer dinler.
/// Mesajlar round-robin (s?rayla) da??t?l?r.
///
///                    ???? Consumer 1
///   Publisher ??? Queue ??? Consumer 2
///                    ???? Consumer 3
///
/// ?? Gerçek Hayat Örne?i:
/// - E-posta gönderme servisi: 1000 mail gönderilecek, 3 worker payla??r
/// - Resim i?leme: Yüklenen resimler farkl? worker'lara da??t?l?r
///
/// ?? Önemli Kavram - Prefetch Count:
/// prefetchCount=1 ? Her consumer ayn? anda sadece 1 mesaj al?r.
/// ??i bitirip ACK göndermeden yeni mesaj almaz.
/// Bu sayede yava? consumer'a daha az i? dü?er (fair dispatch).
/// </summary>
public static class WorkerQueuePublisher
{
    public static async Task PublishAsync()
    {
        Console.WriteLine("???????????????????????????????????????");
        Console.WriteLine("?? SENARYO 2: Worker Queue Publisher");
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

        // Kuyruk olu?tur - durable: true (kal?c?)
        await channel.QueueDeclareAsync(
            queue: RabbitMQConstants.WorkerQueueName,
            durable: true,
            exclusive: false,
            autoDelete: false);

        Console.WriteLine($"? '{RabbitMQConstants.WorkerQueueName}' kuyru?u haz?r.");
        Console.WriteLine("?? 20 adet i? mesaj? gönderiliyor...\n");

        // 20 adet i? gönder
        for (int i = 1; i <= 20; i++)
        {
            var order = new OrderCreatedEvent
            {
                OrderId = i,
                CustomerName = $"Mü?teri {i}",
                TotalAmount = new Random().Next(10, 500)
            };

            var json = JsonSerializer.Serialize(order);
            var body = Encoding.UTF8.GetBytes(json);

            // persistent: true ? Mesaj diske yaz?l?r, RabbitMQ restart olursa kaybolmaz
            var properties = new BasicProperties { Persistent = true };

            await channel.BasicPublishAsync(
                exchange: "",
                routingKey: RabbitMQConstants.WorkerQueueName,
                mandatory: false,
                basicProperties: properties,
                body: body);

            Console.WriteLine($"?? ?? #{i} gönderildi: {order.CustomerName} - {order.TotalAmount:C}");
        }

        Console.WriteLine("\n? 20 i? mesaj? kuyru?a eklendi!");
        Console.WriteLine("?? ?imdi birden fazla Consumer çal??t?r ve mesajlar?n nas?l da??t?ld???n? gözlemle.");
    }
}
