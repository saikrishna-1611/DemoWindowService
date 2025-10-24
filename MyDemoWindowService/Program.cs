using Microsoft.Extensions.Options;
using MyDemoWindowService;
using MyDemoWindowService.Helpers.Classes;
using Microsoft.Extensions.Logging;

var builder = Host.CreateDefaultBuilder(args);

builder.UseWindowsService(Options =>
{
    Options.ServiceName = "My Demo";
}).
ConfigureAppConfiguration((hostingContext, config) =>
{
    Directory.SetCurrentDirectory(AppContext.BaseDirectory); 

    string? environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

    config.Sources.Clear();

    config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
               .AddJsonFile($"appsettings.{environment}.json", optional: true, reloadOnChange: true)
               .AddEnvironmentVariables();

    Console.WriteLine($"Using the appsettings.{environment}.json file");
})
.ConfigureServices(services =>
{
    services.AddSingleton<MyDemoService>();
    services.AddHostedService<Worker>();
})
.ConfigureLogging((context,logging) =>
{
    logging.AddConfiguration(context.Configuration.GetSection("Logging"));

})
.Build().Run();

