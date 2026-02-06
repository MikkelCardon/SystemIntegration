using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace WebApplication1;

public class ProducerClass
{
    private IConnection? _connection;
    private IChannel? _channel;
    private readonly ConnectionFactory _factory = new() { HostName = "localhost" };

    
    public async Task InitializeAsync() //Sørger for at vi kun skal oprette channel/kanal en gang.
    {
        if (_channel != null) return;

        _connection = await _factory.CreateConnectionAsync();
        _channel = await _connection.CreateChannelAsync();

        await _channel.QueueDeclareAsync(
            queue: "gateInfo",
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );
    }

    // Send beskeden
    public async Task SendMessageAsync<T>(T payload)
    {
        await InitializeAsync();
        
        if (_channel == null) 
            throw new InvalidOperationException("Call InitializeAsync() first.");

        var json = JsonSerializer.Serialize(payload);
        var body = Encoding.UTF8.GetBytes(json);

        await _channel.BasicPublishAsync(
            exchange: string.Empty,
            routingKey: "gateInfo",
            body: body
        );

        Console.WriteLine($" [x] Sent: {json}");
    }
}