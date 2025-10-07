using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using ThinKing.Clients.MonoKing;
using ThinKing.Clients.MonoKing.Services.Abstractions;


Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

var builder = Host.CreateDefaultBuilder(args).UseSerilog();

builder.ConfigureAppConfiguration((context, config) =>
{
    config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
    config.AddJsonFile($"appsettings.{context.HostingEnvironment.EnvironmentName}.json",
        optional: true, reloadOnChange: true);
    config.AddEnvironmentVariables();
    config.AddCommandLine(args);
});


builder.ConfigureServices((context, services) =>
{
    services.AddMonoKingServices(context.Configuration);
});

try
{
    // Configure Serilog

    Log.Information("Starting MonoKing Chess Client...");

    var host = builder.Build();

    // Run the application
    var app = host.Services.GetRequiredService<IChessApplication>();
    await app.RunAsync();

    Log.Information("MonoKing Chess Client stopped gracefully.");
}
catch (Exception ex)
{
    Log.Fatal(ex, "MonoKing Chess Client terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}