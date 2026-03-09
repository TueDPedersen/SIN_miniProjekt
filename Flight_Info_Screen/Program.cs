namespace Flight_Info_Screen;

using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

class Program
{
    private static List<Flight> _flights = new List<Flight>();

    static async Task Main(string[] args)
    {
        // 1. Connection
        var factory = new ConnectionFactory() { HostName = "localhost" };
        var connection = await factory.CreateConnectionAsync();

        // 2. Channel
        var channel = await connection.CreateChannelAsync();

        // 3. Declare exchange
        await channel.ExchangeDeclareAsync(
            exchange: "flight_updates",
            type: ExchangeType.Fanout);

        // 4. Declare queue
        var queueResult = await channel.QueueDeclareAsync();
        var queueName = queueResult.QueueName;

        // 5. Bind queue
        await channel.QueueBindAsync(
            queue: queueName,
            exchange: "flight_updates",
            routingKey: string.Empty);

        Console.WriteLine("Waiting for flight updates...");

        // 6. Consumer
        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var json = Encoding.UTF8.GetString(body);
            Console.WriteLine(json);

            var flight = JsonSerializer.Deserialize<Flight>(json);
            Console.WriteLine(flight == null ? "Deserialization failed" : "Flight created");
            

            if (flight != null)
            {
                // Find ud af om flyet allerede findes i listen (baseret på FlightNumber)
                var existingFlight = _flights.FirstOrDefault(f => f.FlightNumber == flight.FlightNumber);
                if (existingFlight != null)
                {
                    _flights.Remove(existingFlight);
                }
                
                _flights.Add(flight);

                Console.Clear();
                PrintFlights();
            }

            return Task.CompletedTask;
        };

        // 7. Start consuming
        await channel.BasicConsumeAsync(
            queue: queueName,
            autoAck: true,
            consumer: consumer);

        Console.ReadLine();
    }

    private static void PrintFlights()
    {
        Console.WriteLine("| Flight | Destination | Time | Gate | Status |");
        Console.WriteLine("|--------|-------------|------|------|--------|");

        foreach (var f in _flights)
        {
            Console.WriteLine($"{f.FlightNumber} | {f.Destination} | {f.DepartureTime} | {f.Gate} | {f.Status}");
        }

        Console.WriteLine("|--------|-------------|------|------|--------|");
    }
}