// main entry point of the whole application

using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// CORS client to bypass security issues with different ports between backend and frontend 
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()     // everyone has access
              .AllowAnyMethod()     // allow GET, POST, PUT, DELETE 
              .AllowAnyHeader();    // allow any header
    });
});

// getting address from database from appsetting.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// registration of DbContext --> using SQL Server 
builder.Services.AddDbContext<GPSTracking.Api.Data.TrackingDbContext>(options =>
    options.UseSqlServer(connectionString));

// register Background operation -> enables the MQTT-messages 
builder.Services.AddHostedService<GPSTracking.Api.Services.MqttWorker>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
