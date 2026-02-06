namespace ConsumerClass;

using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

class Program
{
    static async Task Main(string[] args)
    {
        var factory = new ConnectionFactory { HostName = "localhost" };
        using var connection = await factory.CreateConnectionAsync();
        using var channel = await connection.CreateChannelAsync();
        
        await channel.QueueDeclareAsync(
            queue: "gateInfo",
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        Console.WriteLine("Waiting for messages...");
        
        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);
            Console.WriteLine($"Raw message: {message}");
            GateInfo.GateInfo deserialized;
            try
            {
                deserialized = JsonSerializer.Deserialize<GateInfo.GateInfo>(message);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
            
            Console.WriteLine("Received: " + deserialized);
            return Task.CompletedTask;
        };

        await channel.BasicConsumeAsync("gateInfo", autoAck: true, consumer: consumer);

        Console.ReadLine();
    }
}