namespace field_day.Core;

public class Participant
{
    public Guid id { get; set; }
    public string name { get; set; }
    public int score { get; set; }
    public Guid? teamId { get; set; }
}
