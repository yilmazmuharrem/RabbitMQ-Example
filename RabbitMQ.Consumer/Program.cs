using RabbitMQ.Consumer.Examples;

Console.WriteLine(@"
╔══════════════════════════════════════════════════════════════╗
║            🐇 RabbitMQ Consumer - Eğitim Projesi             ║
║                                                              ║
║  RabbitMQ Management UI: http://localhost:15672              ║
║  Kullanıcı: guest / Şifre: guest                            ║
╚══════════════════════════════════════════════════════════════╝
");

Console.WriteLine("Hangi senaryoyu dinlemek istiyorsun?\n");
Console.WriteLine("  1 → Simple Queue      (Basit kuyruk dinleyici)");
Console.WriteLine("  2 → Worker Queue       (İş dağıtımı - birden fazla consumer aç!)");
Console.WriteLine("  3 → Fanout Exchange    (Broadcast dinleyici - email/sms/push seç)");
Console.WriteLine("  4 → Direct Exchange    (Log dinleyici - error/info/all seç)");
Console.WriteLine();

Console.Write("Seçimin: ");
var choice = Console.ReadLine();

// Ctrl+C ile graceful shutdown için CancellationToken kullanıyoruz
using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (s, e) =>
{
    e.Cancel = true;  // Uygulamayı hemen kapatma
    cts.Cancel();     // Token'ı iptal et
    Console.WriteLine("\n👋 Consumer durduruluyor...");
};

try
{
    switch (choice)
    {
        case "1":
            await SimpleQueueConsumer.ConsumeAsync(cts.Token);
            break;

        case "2":
            Console.Write("Worker adı gir (ör: Worker-1): ");
            var workerName = Console.ReadLine() ?? "Worker-1";
            await WorkerQueueConsumer.ConsumeAsync(workerName, cts.Token);
            break;

        case "3":
            Console.Write("Servis tipi gir (email / sms / push): ");
            var serviceName = Console.ReadLine() ?? "email";
            await FanoutExchangeConsumer.ConsumeAsync(serviceName, cts.Token);
            break;

        case "4":
            Console.Write("Log seviyesi gir (error / info / all): ");
            var logLevel = Console.ReadLine() ?? "all";
            await DirectExchangeConsumer.ConsumeAsync(logLevel, cts.Token);
            break;

        default:
            Console.WriteLine("❌ Geçersiz seçim.");
            break;
    }
}
catch (OperationCanceledException)
{
    Console.WriteLine("✅ Consumer başarıyla durduruldu.");
}
catch (Exception ex)
{
    Console.WriteLine($"\n❌ Hata oluştu: {ex.Message}");
    Console.WriteLine("💡 RabbitMQ Docker container'ın çalıştığından emin ol:");
    Console.WriteLine("   docker run -d --hostname my-rabbit --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:management");
}
