namespace field_day.Infrastructure;

using field_day.ApplicationCore;
using Microsoft.EntityFrameworkCore;

public class FieldDayService : IFieldDayService
{
    private readonly FieldDayContext _fieldDays;

    public FieldDayService(FieldDayContext fieldDays)
    {
        this._fieldDays = fieldDays;
    }

    public async Task<List<FieldDay>> GetAllAsync()
    {
        return await _fieldDays.fieldDays.ToListAsync();
    }

    public async Task<FieldDay?> GetByIdAsync(Guid id)
    {
        // comma separated for composite keys
        return await _fieldDays.fieldDays.FindAsync(id);
    }

    public async Task<FieldDay> CreateAsync(DateOnly date, FieldDayStatus status)
    {
        FieldDay f = new(date, status);
        _fieldDays.fieldDays.Add(f);
        await _fieldDays.SaveChangesAsync();
        return f;
    }

    public async Task<List<FieldDay>> GetByStatusAsync(FieldDayStatus status)
    {
        return await _fieldDays.fieldDays.Where(f => f.status.Equals(status)).ToListAsync();
    }
}