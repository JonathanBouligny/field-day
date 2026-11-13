namespace field_day.Infrastructure;

using System.Runtime.CompilerServices;
using field_day.ApplicationCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

public class FieldDayService : IFieldDayService
{
    private readonly FieldDayContext _fieldDays;
    private readonly IMemoryCache _cache;
    private readonly ILogger<FieldDayService> _logger;
    private const string AllKey = "fielddays:all";

    public FieldDayService(FieldDayContext fieldDays, IMemoryCache cache, ILogger<FieldDayService> logger)
    {
        this._fieldDays = fieldDays;
        this._cache = cache;
        this._logger = logger;
    }

    public async Task<List<FieldDay>> GetAllAsync()
    {
        if (_cache.TryGetValue(AllKey, out List<FieldDay>? cached) && cached is not null)
        {
            _logger.LogInformation("Cache hit for {CacheKey}", AllKey);
            return cached;
        }

        _logger.LogInformation("Cache miss for {CacheKey}", AllKey);
        var list = await _fieldDays.fieldDays.ToListAsync();
        _cache.Set(AllKey, list, new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30) });
        return list;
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
        _cache.Remove(AllKey);
        return f;
    }

    public async Task<List<FieldDay>> GetByStatusAsync(FieldDayStatus status)
    {
        return await _fieldDays.fieldDays.Where(f => f.status.Equals(status)).ToListAsync();
    }
}