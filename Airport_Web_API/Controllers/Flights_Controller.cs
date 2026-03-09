using Airport_Web_API.Models;
using Airport_Web_API.Services;
using Microsoft.AspNetCore.Mvc;

namespace Airport_Web_API.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class Flights_Controller : ControllerBase
{
    private Flight_Service flightService;


    public Flights_Controller(Flight_Service flightService)
    {
        this.flightService = flightService;
    }


    [HttpPost]
    [ProducesResponseType(typeof(Flight), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(409)]
    public async Task<ActionResult<Flight>> CreateFlight([FromBody] Flight flight)
    {
        if (flight == null)
        {
            return BadRequest();
        }

        var result = await flightService.addFlight(flight);

        if (result == false)
        {
            return Conflict();
        }

        return Created("api/flight", flight);
    }

    [HttpPut("{flightNumber}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<Flight>> UpdateFlight(String flightNumber, [FromBody] Flight flight)
    {
        if (flightNumber != flight.FlightNumber)
        {
            return BadRequest();
        }

        var result = await flightService.UpdateFlight(flight);
        if (result == false)
        {
            return NotFound();
        }

        return Ok(flight);
    }


    [HttpDelete("{flightNumber}")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult> DeleteFlight(String flightNumber)
    {
        var result = await flightService.removeFlight(flightNumber);
        if (result == false)
        {
            return NotFound();
        }

        return Ok();
    }
}