using Microsoft.EntityFrameworkCore;
using field_day.ApplicationCore;

namespace field_day.Infrastructure;

public class FieldDayContext : DbContext
{
    public DbSet<FieldDay> fieldDays { get; set; }
    public DbSet<Event> events { get; set; }
    public DbSet<Participant> participants { get; set; }
    public DbSet<Team> teams { get; set; }

    public FieldDayContext(DbContextOptions<FieldDayContext> options)
    : base(options)
    {
    }
}