namespace field_day.Api;

public class Participant {
    public int id { get; set; }
    public string name { get; set; }
    public int score { get; set; }
    public int? teamId { get; set; }
}
