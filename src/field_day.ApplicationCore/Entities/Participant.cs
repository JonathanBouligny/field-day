namespace field_day.ApplicationCore;

public class Participant
{
    public Guid id { get; set; }
    public string name { get; set; } = "";
    public int score { get; set; }
    public Guid? teamId { get; set; }
}
