namespace GPSTracking.Api.Models
{
    public class Vehicle
    {
        // ID within the database 
        public int Id { get; set; }

        // shown name 
        public string Name { get; set; } = string.Empty;

        // technical ID from MQTT-Topic
        public string MqttTopicId { get; set; } = string.Empty; 
    }
}
