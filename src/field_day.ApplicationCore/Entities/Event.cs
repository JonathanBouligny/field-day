namespace field_day.ApplicationCore;

public class Event
{
    public DateOnly Date { get; set; }

    public Guid id { get; set; }

    public string name { get; set; }

    public List<Guid> participants;

    public List<Guid> winners;
}