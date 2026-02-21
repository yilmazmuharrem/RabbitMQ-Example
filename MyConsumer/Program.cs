// bağlantı oluşturma


using RabbitMQ.Client;
using RabbitMQ.Client.Events;

var factory = new ConnectionFactory
{
    HostName = "localhost",
    Port = 5672,
    UserName = "guest",
    Password = "guest"
};

using IConnection connection = await factory.CreateConnectionAsync();
await using var channel = await connection.CreateChannelAsync();


await channel.QueueDeclareAsync(
   queue: "kuyrukmuharrem",
   durable: true,
   exclusive: false,
   autoDelete: false);



//quedan mesajları almak için bir consumer oluşturuyoruz. RabbitMQ.Client kütüphanesinde AsyncEventingBasicConsumer sınıfı, mesajları asenkron olarak almak için kullanılır. Received olayına bir event handler ekleyerek, her mesaj alındığında çalışacak kodu tanımlayabiliriz.

AsyncEventingBasicConsumer consumer = new(channel);

await channel.BasicConsumeAsync(
    queue: "kuyrukmuharrem",
    autoAck: false,
    consumer: consumer);




consumer.ReceivedAsync += async (model, ea) =>
{
    var body = ea.Body.ToArray();
    var message = System.Text.Encoding.UTF8.GetString(body);
    Console.WriteLine("Gelen message: " + message);
    await Task.Yield();
};

//var consumer = new AsyncEventingBasicConsumer(channel);
//consumer.Received += async (model, ea) =>
//{
//    var body = ea.Body.ToArray();
//    var message = System.Text.Encoding.UTF8.GetString(body);
//    Console.WriteLine("Received message: " + message);
//    await Task.Yield();
//};

//await channel.BasicConsumeAsync(
//    queue: "kuyrukmuharrem",
//    autoAck: true,
//    consumer: consumer);

//Console.ReadLine();