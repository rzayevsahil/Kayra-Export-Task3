using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using KayraExportTask3.LogService.Infrastructure.Data;
using KayraExportTask3.LogService.Infrastructure.Events;
using KayraExportTask3.LogService.Infrastructure.External;
using Serilog;
using System.Reflection;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithProperty("Application", "LogService")
    .WriteTo.Console()
    .WriteTo.Seq(builder.Configuration["Seq:Url"] ?? "http://localhost:5341")
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configure Swagger
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Log Service API", Version = "v1" });
});

// Database Configuration
builder.Services.AddDbContext<LogDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// MediatR Configuration
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

// Register Event Handlers
builder.Services.AddScoped<ProductCreatedEventHandler>();
builder.Services.AddScoped<ProductUpdatedEventHandler>();
builder.Services.AddScoped<ProductDeletedEventHandler>();

// Register RabbitMQ Event Bus Consumer as Hosted Service
builder.Services.AddHostedService<RabbitMQEventBusConsumer>();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();

app.MapControllers();

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "Log Service" }))
    .WithTags("Health");

// Use Serilog for request logging
app.UseSerilogRequestLogging();

// Database migration (for development - in production use migration scripts)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<LogDbContext>();
        context.Database.Migrate();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating the database.");
    }
}

try
{
    Log.Information("Log Service starting up");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Log Service failed to start");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
