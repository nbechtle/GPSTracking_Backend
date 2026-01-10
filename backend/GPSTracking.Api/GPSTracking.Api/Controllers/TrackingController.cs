// centerpiece of the API -> communication of frontend and backend 
// loading the libraries 
using GPSTracking.Api.Data;     
using GPSTracking.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GPSTracking.Api.Controllers
{
    // Base address of the API: /api/Tracking
    [Route("api/[controller]")]  // [...] as a placeholder, name will be "Tracking" because of the name from the .cs
    [ApiController]
    public class TrackingController : ControllerBase
    {
        // private variable _context for saving the key to the database 
        private readonly TrackingDbContext _context;

        // Constructor: Injecting the database connection
        public TrackingController(TrackingDbContext context)  
        {
            _context = context;
        }

        // GET: api/Tracking/vehicles
        // Endpoint that returns a list of vehicles INCLUDING their latest GPS position
        [HttpGet("vehicles")]
        public async Task<IActionResult> GetVehicles()
        {
            // We use LINQ to join the Vehicles table with the latest entry from GpsCoordinates
            var vehiclesWithLocation = await _context.Vehicles
                .Select(v => new
                {
                    v.Id,
                    v.Name,
                    v.MqttTopicId,
                    // Subquery: Find the newest coordinate for this vehicle
                    LatestData = _context.GpsCoordinates
                        .Where(g => g.VehicleId == v.Id)
                        .OrderByDescending(g => g.Timestamp)
                        .FirstOrDefault()
                })
                .Select(result => new
                {
                    // Flatten the result into a clean JSON object for the frontend
                    result.Id,
                    result.Name,
                    result.MqttTopicId,
                    // If data exists, take it; otherwise return null
                    Latitude = result.LatestData != null ? result.LatestData.Latitude : (double?)null,
                    Longitude = result.LatestData != null ? result.LatestData.Longitude : (double?)null,
                    Timestamp = result.LatestData != null ? result.LatestData.Timestamp : (DateTime?)null
                })
                .ToListAsync();

            return Ok(vehiclesWithLocation);
        }

        // POST: api/Tracking/vehicle
        // Endpoint to create an entry for a new vehicle
        [HttpPost("vehicle")]
        public async Task<ActionResult<Vehicle>> CreateVehicle(Vehicle vehicle)
        {
            // Add the new vehicle to the DbSet
            _context.Vehicles.Add(vehicle);

            // Save changes to the database (SQL INSERT)
            await _context.SaveChangesAsync();

            return Ok(vehicle);
        }

        // GET: api/Tracking/history/{id}
        // Endpoint to get the route history for a specific vehicle
        [HttpGet("history/{id}")]
        public async Task<ActionResult<IEnumerable<GpsCoordinate>>> GetHistory(int id)
        {
            // Check if the vehicle exists
            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle == null)
            {
                return NotFound("Vehicle not found");
            }

            // Get coordinates from the database
            // Sorted by time (newest first), limited to the last 100 points
            var history = await _context.GpsCoordinates
                .Where(c => c.VehicleId == id)
                .OrderByDescending(c => c.Timestamp)
                .Take(100)
                .ToListAsync();

            return Ok(history);
        }
        // DELETE: api/Tracking/vehicle/{id}
        // Deleting a vehicle with all corresponding coordinates
        [HttpDelete("vehicle/{id}")]
        public async Task<IActionResult> DeleteVehicle(int id)
        {
            // search the vehicle 
            var vehicle = await _context.Vehicles.FindAsync(id);
            if (vehicle == null)
            {
                return NotFound("Vehicle not found");
            }

            // deleting the coordinates first within the database
            var coordinates = _context.GpsCoordinates.Where(c => c.VehicleId == id);
            _context.GpsCoordinates.RemoveRange(coordinates);

            // deleting the corresponding vehicle
            _context.Vehicles.Remove(vehicle);

            await _context.SaveChangesAsync();

            return Ok($"Vehicle with ID {id} and all the corresponding data has been deleted.");
        }
    }
}
