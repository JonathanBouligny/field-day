using field_day.ApplicationCore;
using field_day.Infrastructure;
using Microsoft.EntityFrameworkCore;
using LaunchDarkly.Sdk.Server;
using LaunchDarkly.Sdk.Server.Integrations;
using LaunchDarkly.Sdk.Server.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<FieldDayContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("FieldDay")
));

// Add services to the container.
builder.Services.AddScoped<IFieldDayService, FieldDayService>();

string path = Path.Combine(builder.Environment.ContentRootPath, "flags.json");
string? sdkKey = builder.Configuration["LaunchDarkly:SdkKey"];
Configuration ldConfig = string.IsNullOrEmpty(sdkKey) ?
Configuration.Builder("local-file-only").DataSource(FileData.DataSource().FilePaths(path).AutoUpdate(true)).Events(Components.NoEvents).Build()
: Configuration.Builder(sdkKey).Build();
builder.Services.AddSingleton<ILdClient>(_ => new LdClient(ldConfig));

builder.Services.AddAuthorization();
builder.Services.AddAuthentication("Bearer").AddJwtBearer();
builder.Services.AddMemoryCache();
builder.Services.AddProblemDetails();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


app.Run();
