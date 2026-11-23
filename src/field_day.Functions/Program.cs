using Azure.Monitor.OpenTelemetry.Exporter;
using field_day.Infrastructure;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Azure.Functions.Worker.OpenTelemetry;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using field_day.ApplicationCore;
using LaunchDarkly.Sdk.Server.Interfaces;
using LaunchDarkly.Sdk.Server;
using LaunchDarkly.Sdk.Server.Integrations;


var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("APPLICATIONINSIGHTS_CONNECTION_STRING")))
{
    builder.Services.AddOpenTelemetry()
        .UseFunctionsWorkerDefaults()
        .UseAzureMonitorExporter();
}

builder.Services.AddDbContext<FieldDayContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("FieldDay")));
builder.Services.AddScoped<IFieldDayService, FieldDayService>();
builder.Services.AddSingleton<ITemplateStore, FileTemplateStore>(_ => new FileTemplateStore(Path.Combine(AppContext.BaseDirectory, "templates")));
builder.Services.AddSingleton<IEmailSender, LoggingEmailSender>();


string path = Path.Combine(AppContext.BaseDirectory, "flags.json");
string? sdkKey = builder.Configuration["LaunchDarkly:SdkKey"];
Configuration ldConfig = string.IsNullOrEmpty(sdkKey) ?
Configuration.Builder("local-file-only").DataSource(FileData.DataSource().FilePaths(path).AutoUpdate(true)).Events(Components.NoEvents).Build()
: Configuration.Builder(sdkKey).Build();
builder.Services.AddSingleton<ILdClient>(_ => new LdClient(ldConfig));

builder.Services.AddMemoryCache();

builder.Build().Run();
