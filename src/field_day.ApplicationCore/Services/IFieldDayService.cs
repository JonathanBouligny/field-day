namespace field_day.ApplicationCore;

public interface IFieldDayService
{
    // async goes on implementations not on interfaces
    public Task<List<FieldDay>> GetAllAsync();
    public Task<FieldDay?> GetByIdAsync(Guid id);
    public Task<FieldDay> CreateAsync(DateOnly date, FieldDayStatus status);
    public Task<List<FieldDay>> GetByStatusAsync(FieldDayStatus status);
}