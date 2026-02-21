using RabbitMQ.Publisher.Examples;

Console.WriteLine(@"
╔══════════════════════════════════════════════════════════════╗
║            🐇 RabbitMQ Publisher - Eğitim Projesi            ║
║                                                              ║
║  RabbitMQ Management UI: http://localhost:15672              ║
║  Kullanıcı: guest / Şifre: guest                            ║
╚══════════════════════════════════════════════════════════════╝
");

while (true)
{
    Console.WriteLine("Hangi senaryoyu çalıştırmak istiyorsun?\n");
    Console.WriteLine("  1 → Simple Queue      (Basit kuyruk, tek producer-consumer)");
    Console.WriteLine("  2 → Worker Queue       (Birden fazla consumer ile iş dağıtımı)");
    Console.WriteLine("  3 → Fanout Exchange    (Broadcast - tüm kuyruklara yayın)");
    Console.WriteLine("  4 → Direct Exchange    (RoutingKey ile yönlendirme)");
    Console.WriteLine("  0 → Çıkış\n");

    Console.Write("Seçimin: ");
    var choice = Console.ReadLine();

    Console.WriteLine();

    try
    {
        switch (choice)
        {
            case "1":
                await SimpleQueuePublisher.PublishAsync();
                break;
            case "2":
                await WorkerQueuePublisher.PublishAsync();
                break;
            case "3":
                await FanoutExchangePublisher.PublishAsync();
                break;
            case "4":
                await DirectExchangePublisher.PublishAsync();
                break;
            case "0":
                Console.WriteLine("👋 Görüşürüz!");
                return;
            default:
                Console.WriteLine("❌ Geçersiz seçim. 1-4 arası bir sayı gir.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n❌ Hata oluştu: {ex.Message}");
        Console.WriteLine("💡 RabbitMQ Docker container'ın çalıştığından emin ol:");
        Console.WriteLine("   docker run -d --hostname my-rabbit --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:management\n");
    }

    Console.WriteLine("\n─────────────────────────────────────────\n");
}
