namespace Airport_Web_API.Models;

public class Flight
{
    public String FlightNumber { get; set; }
    public String Destination { get; set; }
    public DateTime DepartureTime { get; set; }
    public String Gate { get; set; }
    public Status Status { get; set; }
}