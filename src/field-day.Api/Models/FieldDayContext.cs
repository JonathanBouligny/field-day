using Microsoft.EntityFrameworkCore;

namespace field_day.Api;

public class FieldDayContext : DbContext
{
    public DbSet<FieldDay> Blogs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=fieldday;Username=postgres;Password=REDACTED");
    }
}
