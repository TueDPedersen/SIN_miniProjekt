using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using Airport_Web_API.Models;

namespace Airport_Web_API.Services;

public class RabbitMQ_Service
{
    private IConnection connection;
    private IChannel channel;

    public RabbitMQ_Service()
    {
        var factory = new ConnectionFactory()
        {
            HostName = "localhost"
        };

        connection = factory.CreateConnectionAsync().Result;
        channel = connection.CreateChannelAsync().Result;

        channel.ExchangeDeclareAsync(
            exchange: "flight_updates",
            type: ExchangeType.Fanout
        ).Wait();
    }

    public async Task PublishFlightUpdate(Flight flight)
    {
        var json = JsonSerializer.Serialize(flight);
        var body = Encoding.UTF8.GetBytes(json);

        await channel.BasicPublishAsync(
            exchange: "flight_updates",
            routingKey: string.Empty,
            body: body
        );
    }
}