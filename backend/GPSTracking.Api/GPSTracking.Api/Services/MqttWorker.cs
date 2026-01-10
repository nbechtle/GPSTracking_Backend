// actively waiting for signals from the vehicles 

using GPSTracking.Api.Data;
using GPSTracking.Api.Models;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Extensions.ManagedClient;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;
using System.Collections.Concurrent;

namespace GPSTracking.Api.Services
{
    // BackgroundService = template from Microsoft which is always running 
    public class MqttWorker : BackgroundService
    {
        private readonly IManagedMqttClient _mqttClient; // Connection to the HiveMQ Website 

        // with every message we get a new connection to the database
        private readonly IServiceScopeFactory _scopeFactory;

        // access to the configuration
        private readonly IConfiguration _configuration;

        // part of the Coordinates waiting for the other part
        private static ConcurrentDictionary<string, PendingGps> _buffer = new();

        public MqttWorker(IServiceScopeFactory scopeFactory, IConfiguration configuration)
        {
            // create MQTT-Client
            _mqttClient = new MqttFactory().CreateManagedMqttClient();
            _scopeFactory = scopeFactory;
            _configuration = configuration;
        }

        // this method runs as soon as the backend starts 
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // reading the values from appsettings.json
            var brokerAddress = _configuration["MqttSettings:BrokerAddress"];
            var port = _configuration.GetValue<int>("MqttSettings:Port");
            var topic = _configuration["MqttSettings:Topic"];

            // for testing: public Server from HiveMQ
            var mqttClientOptions = new MqttClientOptionsBuilder()
                .WithTcpServer(brokerAddress, port)
                .Build();

            var managedClientOptions = new ManagedMqttClientOptionsBuilder()
                .WithClientOptions(mqttClientOptions)
                .Build();

            // what has to be done if a message is received 
            _mqttClient.ApplicationMessageReceivedAsync += ProcessMessage;

            await _mqttClient.StartAsync(managedClientOptions);

            // using the variable from the config
            await _mqttClient.SubscribeAsync(topic);

            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }
        }

        // this method calls up for every incoming message 
        private async Task ProcessMessage(MqttApplicationMessageReceivedEventArgs e)
        {
            // transfer bytes and bits into readable text 
            var payloadText = Encoding.UTF8.GetString(e.ApplicationMessage.PayloadSegment.ToArray());
            Console.WriteLine($"[MQTT] Raw data: {payloadText}");

            try
            {
                // convert json in an object
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var data = JsonSerializer.Deserialize<StihlPayloadDto>(payloadText, options);

                if (data == null || string.IsNullOrEmpty(data.TP)) return;

                // put in buffer or refresh
                var pending = _buffer.GetOrAdd(data.TP, new PendingGps());

                // put data in
                if (data.Tag == "Lat") pending.Lat = data.Val / 10000000.0;
                if (data.Tag == "Lon") pending.Lon = data.Val / 10000000.0;

                // save the timestamp
                pending.LastUpdate = DateTime.UtcNow;

                Console.WriteLine($" Buffer for {data.TP}: Lat={pending.Lat}, Lon={pending.Lon}");

                // check for both coordinates 
                if (pending.Lat.HasValue && pending.Lon.HasValue)
                {
                    // yes --> save
                    await SaveToDatabase(data.TP, pending.Lat.Value, pending.Lon.Value);

                    // clear the buffer for the next coordinates
                    pending.Lat = null;
                    pending.Lon = null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($" !!! Error: {ex.Message}");
            }
        }

        private async Task SaveToDatabase(string topicId, double lat, double lon)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<TrackingDbContext>();

                // searching for the correct vehicle
                var vehicle = await dbContext.Vehicles
                    .FirstOrDefaultAsync(v => v.MqttTopicId == topicId);

                if (vehicle != null)
                {
                    // define German time
                    // for lokal Windows 
                    string timeZoneId = "W. Europe Standard Time";

                    try
                    {
                        // try to find Time Zone 
                        var germanTimeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);

                        // create UTC into German Time Zone 
                        var germanTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, germanTimeZone);

                        var newCoordinate = new GpsCoordinate
                        {
                            Latitude = lat,
                            Longitude = lon,
                            Timestamp = germanTime,
                            VehicleId = vehicle.Id
                        };

                        dbContext.GpsCoordinates.Add(newCoordinate);
                        await dbContext.SaveChangesAsync();
                        Console.WriteLine($"Coordinate saved into the database (Time: {germanTime})");
                    }
                    catch (TimeZoneNotFoundException)
                    {
                        // Fallback
                        Console.WriteLine("Timezone not found, use UTC.");

                    }
                }
                else
                {
                    Console.WriteLine($"Vehicle with ID '{topicId}' is not found within the database");
                }
            }
        }

        // helping class for buffer
        public class PendingGps
        {
            public double? Lat { get; set; }
            public double? Lon { get; set; }
            public DateTime LastUpdate { get; set; }
        }

        // json from STIHL
        public class StihlPayloadDto
        {
            public string? TP { get; set; }
            public string? Tag { get; set; }
            public long Val { get; set; }
        }
    }
}