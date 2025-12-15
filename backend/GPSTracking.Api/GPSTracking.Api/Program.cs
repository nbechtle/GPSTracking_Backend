using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// getting address from database from appsetting.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// registration of DbContext --> using SQL Server 
builder.Services.AddDbContext<GPSTracking.Api.Data.TrackingDbContext>(options =>
    options.UseSqlServer(connectionString));

// register Background operation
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

app.UseAuthorization();

app.MapControllers();

app.Run();
