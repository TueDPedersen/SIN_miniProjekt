namespace Airport_Web_API.Services;

using Models;

public class Flight_Service
{
    private static List<Flight> flights = new List<Flight>();

    private RabbitMQ_Service rabbitService;

    public Flight_Service(RabbitMQ_Service rabbitMqService)
    {
        this.rabbitService = rabbitMqService;
    }


    public async Task<bool> addFlight(Flight flight)
    {
        foreach (Flight f in flights)
        {
            if (f.FlightNumber == flight.FlightNumber)
            {
                return false;
            }
        }

        flights.Add(flight);
        await rabbitService.PublishFlightUpdate(flight);
        return true;
    }

    public async Task<bool> removeFlight(string flightNumber_to_delete)
    {
        var flight = flights.FirstOrDefault(f => f.FlightNumber == flightNumber_to_delete);
        if (flight == null)
        {
            return false;
        }
        flights.Remove(flight);

        await rabbitService.PublishFlightUpdate(flight);
        return true;
    }

    public async Task<bool> UpdateFlight(Flight updatedFlight)
    {
        foreach (Flight f in flights)
        {
            if (f.FlightNumber == updatedFlight.FlightNumber)
            {
                f.Destination = updatedFlight.Destination;
                f.DepartureTime = updatedFlight.DepartureTime;
                f.Gate = updatedFlight.Gate;
                f.Status = updatedFlight.Status;

                await rabbitService.PublishFlightUpdate(updatedFlight);
                return true;
            }
        }

        return false;
    }
}