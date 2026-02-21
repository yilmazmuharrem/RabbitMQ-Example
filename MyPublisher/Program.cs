using RabbitMQ.Client;



// temel bilgilerle bir ConnectionFactory oluşturuyoruz. RabbitMQ'ya baglanmak için bu bilgileri kullanacağız.
var factory = new ConnectionFactory
{
    HostName = "localhost",
    Port = 5672,
    UserName = "guest",
    Password = "guest"
};

// bağlantıyı açıyoruz. Connection, TCP bağlantısıdır ve genellikle bir tane yeterlidir.

using IConnection connection = await factory.CreateConnectionAsync();
await using var channel = await connection.CreateChannelAsync();


// mesaj göndermek istediğimiz kuyruğu tanımlıyoruz. Eğer kuyruk yoksa oluşturulur, varsa mevcut olan kullanılır.

await channel.QueueDeclareAsync(
   queue: "kuyrukmuharrem",
   durable: true,
   exclusive: false,
   autoDelete: false);



// mesajımızı JSON formatına çevirip byte dizisine dönüştürüyoruz. RabbitMQ mesajları byte[] olarak gönderilir.
for (int i = 0; i < 100; i++)
{
    var order = new
    {
        OrderId = new Random().Next(1, 200),
        CustomerName = "Muharrem Yılmaz",
        TotalAmount = new Random().Next(1, 200)
    };
    // rabbitmq'ya göndermek için mesajı json'a çeviriyoruz
    string jsonMessage = System.Text.Json.JsonSerializer.Serialize(order);
    byte[] messageBody = System.Text.Encoding.UTF8.GetBytes(jsonMessage);
    await channel.BasicPublishAsync(
       exchange: "",
       routingKey: "kuyrukmuharrem",
       body: messageBody);
}

Console.ReadLine();