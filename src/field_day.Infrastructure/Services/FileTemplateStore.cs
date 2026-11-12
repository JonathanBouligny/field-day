namespace field_day.Infrastructure;

using field_day.ApplicationCore;

public class FileTemplateStore : ITemplateStore
{
    private readonly string _root;

    public FileTemplateStore(string root)
    {
        _root = root;
    }

    public Task<string> GetAsync(string name, string version)
    {
        var path = Path.Combine(_root, version, name + ".txt");
        return File.ReadAllTextAsync(path);
    }
}