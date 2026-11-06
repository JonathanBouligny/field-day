namespace field_day.Core;

public interface IFieldDayService
{
    // async goes on implementations not on interfaces
    public Task<List<FieldDay>> GetAllAsync();
    public Task<FieldDay?> GetByIdAsync(Guid id);
    public Task<FieldDay> CreateAsync(DateOnly date, FieldDayStatus status);
}