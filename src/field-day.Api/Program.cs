using field_day.Infrastructure;
using Microsoft.EntityFrameworkCore;

// protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
// {
//     optionsBuilder.UseNpgsql(
//         "Host=localhost;Port=5432;Database=fieldday;Username=postgres;Password=REDACTED");
// }

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<FieldDayContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("FieldDay")
));
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
