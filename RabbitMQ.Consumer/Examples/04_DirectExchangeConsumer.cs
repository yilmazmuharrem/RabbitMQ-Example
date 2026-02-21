using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Shared;
using RabbitMQ.Shared.Models;

namespace RabbitMQ.Consumer.Examples;

/// <summary>
/// ????????????????????????????????????????????????????????????????
/// ?? SENARYO 4: DIRECT EXCHANGE CONSUMER (Yönlendirmeli Dinleyici)
/// ????????????????????????????????????????????????????????????????
/// 
/// Sadece belirtilen routing key'e sahip mesajlar? dinler.
/// - "error" consumer ? Sadece error loglar? al?r
/// - "info" consumer  ? Sadece info loglar? al?r
/// - "all" consumer   ? Her iki kuyru?u da dinler
///
/// ?? Önemli Kavram - Binding:
/// Bind = Exchange ile Queue aras?ndaki ba?lant?.
/// Bir queue birden fazla routing key ile bind edilebilir.
/// Bir exchange'e birden fazla queue bind edilebilir.
/// </summary>
public static class DirectExchangeConsumer
{
    public static async Task ConsumeAsync(string logLevel, CancellationToken cancellationToken)
    {
        Console.WriteLine("???????????????????????????????????????");
        Console.WriteLine($"?? SENARYO 4: Direct Exchange Consumer [Log Level: {logLevel}]");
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

        // Exchange ve kuyruklar? declare et
        await channel.ExchangeDeclareAsync(
            exchange: RabbitMQConstants.DirectExchangeName,
            type: ExchangeType.Direct,
            durable: true,
            cancellationToken: cancellationToken);

        await channel.QueueDeclareAsync(RabbitMQConstants.ErrorQueueName, durable: true, exclusive: false, autoDelete: false, cancellationToken: cancellationToken);
        await channel.QueueDeclareAsync(RabbitMQConstants.InfoQueueName, durable: true, exclusive: false, autoDelete: false, cancellationToken: cancellationToken);

        await channel.QueueBindAsync(RabbitMQConstants.ErrorQueueName, RabbitMQConstants.DirectExchangeName, RabbitMQConstants.ErrorRoutingKey, cancellationToken: cancellationToken);
        await channel.QueueBindAsync(RabbitMQConstants.InfoQueueName, RabbitMQConstants.DirectExchangeName, RabbitMQConstants.InfoRoutingKey, cancellationToken: cancellationToken);

        // Hangi kuyru?u/kuyruklar? dinleyece?imizi belirle
        var queuesToConsume = logLevel.ToLower() switch
        {
            "error" => new[] { RabbitMQConstants.ErrorQueueName },
            "info" => new[] { RabbitMQConstants.InfoQueueName },
            "all" => new[] { RabbitMQConstants.ErrorQueueName, RabbitMQConstants.InfoQueueName },
            _ => throw new ArgumentException($"Geçersiz log level: {logLevel}. 'error', 'info' veya 'all' olmal?.")
        };

        await channel.BasicQosAsync(0, 1, false);

        foreach (var queue in queuesToConsume)
        {
            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (sender, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                var log = JsonSerializer.Deserialize<LogMessage>(message);

                var icon = log?.Level == "error" ? "??" : "??";
                Console.WriteLine($"{icon} [{logLevel.ToUpper()} Consumer] Log al?nd?: {log}");

                await channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
            };

            await channel.BasicConsumeAsync(
                queue: queue,
                autoAck: false,
                consumer: consumer,
                cancellationToken: cancellationToken);

            Console.WriteLine($"?? '{queue}' kuyru?u dinleniyor...");
        }

        Console.WriteLine($"\n? [{logLevel.ToUpper()}] Log mesajlar? bekleniyor... (Ç?kmak için Ctrl+C)\n");
        await Task.Delay(Timeout.Infinite, cancellationToken);
    }
}
