namespace field_day.ApplicationCore;

public class Event
{
    public DateOnly Date { get; set; }

    public Guid id { get; set; }

    public string name { get; set; } = "";

    // Public fields, not properties, so EF Core and System.Text.Json ignore them.
    // Mapping them is a schema change and was left out of scope.
    public List<Guid> participants = new();

    public List<Guid> winners = new();
}
