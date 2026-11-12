namespace field_day.ApplicationCore;

public interface ITemplateStore
{
    public Task<string> GetAsync(string name, string version);
}