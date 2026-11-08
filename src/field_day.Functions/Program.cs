using Azure.Monitor.OpenTelemetry.Exporter;
using field_day.Infrastructure;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Azure.Functions.Worker.OpenTelemetry;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using OpenTelemetry;
using field_day.Infrastructure;
using Microsoft.EntityFrameworkCore;
using field_day.ApplicationCore;
using Microsoft.Extensions.Configuration;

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
builder.Services.AddSingleton<IEmailSender, LoggingEmailSender>();

builder.Build().Run();
