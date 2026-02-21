using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Shared;
using RabbitMQ.Shared.Models;

namespace RabbitMQ.Consumer.Examples;

/// <summary>
/// ????????????????????????????????????????????????????????????????
/// ?? SENARYO 2: WORKER QUEUE CONSUMER (?? Da??t?m?)
/// ????????????????????????????????????????????????????????????????
/// 
/// Bu consumer'? birden fazla terminal/instance'ta çal??t?r?rsan,
/// mesajlar round-robin (s?rayla) da??t?l?r.
///
/// ?? Önemli Kavram - QoS (Quality of Service) / Prefetch:
/// BasicQos(prefetchCount: 1) ? Consumer ayn? anda sadece 1 mesaj al?r.
/// ACK göndermeden yeni mesaj almaz.
/// 
/// Bu neden önemli?
/// ? Consumer A h?zl?, Consumer B yava? diyelim.
///   Prefetch olmadan: A ve B'ye e?it da??t?l?r (B y???l?r).
///   Prefetch=1 ile: ??i biten yeni mesaj al?r (adil da??t?m).
/// </summary>
public static class WorkerQueueConsumer
{
    public static async Task ConsumeAsync(string workerName, CancellationToken cancellationToken)
    {
        Console.WriteLine("???????????????????????????????????????");
        Console.WriteLine($"?? SENARYO 2: Worker Queue Consumer [{workerName}]");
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

        await channel.QueueDeclareAsync(
            queue: RabbitMQConstants.WorkerQueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: cancellationToken);

        // ??? QoS / Prefetch Ayar? ???
        // prefetchCount: 1 ? Ayn? anda en fazla 1 mesaj al
        // Bu sayede yava? consumer'a daha az i? dü?er
        await channel.BasicQosAsync(
            prefetchSize: 0,       // 0 = s?n?rs?z boyut
            prefetchCount: 1,      // Ayn? anda 1 mesaj
            global: false);        // false = bu consumer için geçerli

        Console.WriteLine($"?? [{workerName}] '{RabbitMQConstants.WorkerQueueName}' kuyru?unu dinliyor...");
        Console.WriteLine("?? Birden fazla terminal aç ve bu consumer'? çal??t?r.\n");

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (sender, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);
            var order = JsonSerializer.Deserialize<OrderCreatedEvent>(message);

            Console.WriteLine($"?? [{workerName}] ?? al?nd?: {order}");

            // Gerçek bir i? simüle et (1-3 saniye aras?)
            var processingTime = new Random().Next(1000, 3000);
            Console.WriteLine($"   ? [{workerName}] ??leniyor... ({processingTime}ms)");
            await Task.Delay(processingTime);

            // ?? bitti, ACK gönder
            await channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
            Console.WriteLine($"   ? [{workerName}] ?? tamamland?!\n");
        };

        await channel.BasicConsumeAsync(
            queue: RabbitMQConstants.WorkerQueueName,
            autoAck: false,        // Manual ACK (güvenli)
            consumer: consumer,
            cancellationToken: cancellationToken);

        Console.WriteLine("? Mesaj bekleniyor... (Ç?kmak için Ctrl+C)\n");
        await Task.Delay(Timeout.Infinite, cancellationToken);
    }
}
