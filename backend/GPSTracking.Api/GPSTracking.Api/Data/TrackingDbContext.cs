using GPSTracking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GPSTracking.Api.Data
{
    public class TrackingDbContext : DbContext
    {
        // putting the settings in 
        public TrackingDbContext(DbContextOptions<TrackingDbContext> options)
            : base(options) 
        { 
        }

        // table 
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<GpsCoordinate> GpsCoordinates { get; set; }
    }
}
