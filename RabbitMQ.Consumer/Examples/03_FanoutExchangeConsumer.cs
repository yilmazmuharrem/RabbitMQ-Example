using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Shared;

namespace RabbitMQ.Consumer.Examples;

/// <summary>
/// ????????????????????????????????????????????????????????????????
/// ?? SENARYO 3: FANOUT EXCHANGE CONSUMER (Broadcast Dinleyici)
/// ????????????????????????????????????????????????????????????????
/// 
/// Her consumer kendi geçici (temporary) kuyru?unu olu?turur
/// ve fanout exchange'e ba?lar. Exchange'e gelen her mesaj
/// tüm ba?l? kuyruklara kopyalan?r.
///
/// ?? Önemli Kavram - Temporary Queue:
/// QueueDeclare() parametresiz ça?r?l?rsa RabbitMQ otomatik
/// benzersiz isimli geçici kuyruk olu?turur.
/// Consumer kapan?nca kuyruk da silinir (autoDelete, exclusive).
///
/// Bu neden önemli?
/// ? Her servis kendi kuyru?unu al?r
/// ? Email servisi kapansa bile SMS servisi çal??maya devam eder
/// ? Mesaj kayb? olmaz, her servis ba??ms?zd?r
/// </summary>
public static class FanoutExchangeConsumer
{
    public static async Task ConsumeAsync(string serviceName, CancellationToken cancellationToken)
    {
        Console.WriteLine("???????????????????????????????????????");
        Console.WriteLine($"?? SENARYO 3: Fanout Exchange Consumer [{serviceName}]");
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

        // Exchange'i declare et (zaten varsa sorun olmaz)
        await channel.ExchangeDeclareAsync(
            exchange: RabbitMQConstants.FanoutExchangeName,
            type: ExchangeType.Fanout,
            durable: true,
            cancellationToken: cancellationToken);

        // ??? Geçici Kuyruk Olu?tur ???
        // Parametresiz QueueDeclare ? RabbitMQ benzersiz isim üretir
        // exclusive: true ? Sadece bu ba?lant? kullanabilir
        // autoDelete ? Ba?lant? kapan?nca silinir
        var queueDeclareResult = await channel.QueueDeclareAsync(
            queue: "",            // Bo? = RabbitMQ otomatik isim verir
            durable: false,
            exclusive: true,      // Sadece bu consumer kullanabilir
            autoDelete: true,     // Consumer kapan?nca kuyruk silinir
            cancellationToken: cancellationToken);

        var queueName = queueDeclareResult.QueueName;

        // ??? Kuyru?u Exchange'e Ba?la ???
        // Fanout'ta routingKey önemsiz
        await channel.QueueBindAsync(
            queue: queueName,
            exchange: RabbitMQConstants.FanoutExchangeName,
            routingKey: "",
            cancellationToken: cancellationToken);

        Console.WriteLine($"? [{serviceName}] Geçici kuyruk olu?turuldu: {queueName}");
        Console.WriteLine($"? [{serviceName}] Exchange'e ba?land?: {RabbitMQConstants.FanoutExchangeName}\n");

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (sender, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            Console.WriteLine($"?? [{serviceName}] Bildirim al?nd?: {message}");

            // Servise özel i?lem simülasyonu
            switch (serviceName.ToLower())
            {
                case "email":
                    Console.WriteLine($"   ?? [{serviceName}] E-posta gönderiliyor...");
                    break;
                case "sms":
                    Console.WriteLine($"   ?? [{serviceName}] SMS gönderiliyor...");
                    break;
                case "push":
                    Console.WriteLine($"   ?? [{serviceName}] Push notification gönderiliyor...");
                    break;
            }

            await channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
            Console.WriteLine($"   ? [{serviceName}] ??lem tamamland?!\n");
        };

        await channel.BasicConsumeAsync(
            queue: queueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: cancellationToken);

        Console.WriteLine($"? [{serviceName}] Bildirim bekleniyor... (Ç?kmak için Ctrl+C)\n");
        await Task.Delay(Timeout.Infinite, cancellationToken);
    }
}
