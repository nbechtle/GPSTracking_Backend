using GPSTracking.Api.Data;
using GPSTracking.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GPSTracking.Api.Controllers
{
    // address of the API
    [Route("api/[controller]")]
    [ApiController]
    public class TrackingController : ControllerBase
    {
        private readonly TrackingDbContext _context;

        // getting the database connection
        public TrackingController(TrackingDbContext context)
        {
            _context = context;

        }

        // endpoint gives back a list of vehicles
        [HttpGet("vehicles")]
        public async Task<ActionResult<IEnumerable<Vehicle>>> GetVehicles()
        {
            // query the database for all vehicles and making a list out of it
            return await _context.Vehicles.ToListAsync();
        }

        // endpoint to create an entry for a new vehicle
        [HttpPost("vehicle")]
        public async Task<ActionResult<Vehicle>> CreateVehicle(Vehicle vehicle)
        {
            // put the new vehicle into the database
            _context.Vehicles.Add(vehicle);

            // safe this action --> now the SQL-command INSERT will be done
            await _context.SaveChangesAsync();

            return Ok(vehicle);
        }

        // GET: api/tracking/vehicle/history
        // this point produces the GPS data to the frontend 
        [HttpGet("vehicle/{id}/history")]
        public async Task<ActionResult<IEnumerable<GpsCoordinate>>> GetHistory(int id)
        {
            // check if the vehicle excists
            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle == null)
            {
                return NotFound("Fahrzeug nicht gefunden");
            }

            // getting the coordinates from the database 
            // sort for time (newest first) the last 100 
            var history = await _context.GpsCoordinates
                .Where(c => c.VehicleId == id)
                .OrderByDescending(c => c.Timestamp)
                .Take(100)
                .ToListAsync();
            return history;
        }
    }
}
