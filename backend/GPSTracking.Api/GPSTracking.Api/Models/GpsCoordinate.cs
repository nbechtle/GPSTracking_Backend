namespace GPSTracking.Api.Models
{
    public class GpsCoordinate
    {
        // ID for every point
        public int Id { get; set; }

        // Timestamp for every point 
        public DateTime Timestamp { get; set; }

        // latitude
        public double Latitude { get; set; }

        // longitude
        public double Longitude { get; set; }

        // saving the vehicle ID 
        public int VehicleId { get; set; }

        // "Navigation Property" 
        public Vehicle? Vehicle { get; set; }
    }
}
