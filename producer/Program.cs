using modelsLibrary;

namespace opgave1a;
using System.Text.Json;
using RabbitMQ.Client;
using System.Text;

class Program
{
    static async Task Main(string[] args)
    {
        var factory = new ConnectionFactory { HostName = "localhost" };
        using var connection = await factory.CreateConnectionAsync();
        using var channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: "hello",
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        Person person = new Person("Flemming", 52, "flemming@gmail.com");
        var personJson  = JsonSerializer.Serialize(person);

        string message = personJson;
        var body = Encoding.UTF8.GetBytes(message);

        await channel.BasicPublishAsync(
            exchange: string.Empty,
            routingKey: "hello",
            body: body
        );

        Console.WriteLine("Sent: '" +  message);
        Console.ReadLine();
    }
}