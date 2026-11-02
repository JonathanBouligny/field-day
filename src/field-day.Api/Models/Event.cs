namespace field_day.Api;

public class Event {
    public DateOnly Date { get; set; }

    public int id { get; set; }

    public string name { get; set; }

    public List<Participant> participants;

    public List<Participant> winners;
}