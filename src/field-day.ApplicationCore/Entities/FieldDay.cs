namespace field_day.ApplicationCore;

public class FieldDay
{
    public DateOnly date { get; set; }
    // This could just be sorted in chronological order
    public List<Guid>? events { get; set; }
    public List<Guid>? registeredParticipants { get; set; }
    public Guid id { get; set; }

    public FieldDayStatus status { get; set; } = FieldDayStatus.Draft;

    public FieldDay(DateOnly date, FieldDayStatus status)
    {
        this.id = Guid.CreateVersion7();
        this.date = date;
        this.events = null;
        this.registeredParticipants = null;
        this.status = status;
    }

    // public FieldDay(String id, DateOnly date, FieldDayStatus status)
    // {
    //     if (Guid.TryParse(id, out var hello))
    //     {
    //         this.id = hello;
    //     }
    //     else
    //     {
    //         throw new ArgumentException("Id must be a GUID");
    //     }
    // }
}

// Field Day - events, event schedule, scoreboard, Participants, registration for the day. field day id

// Events - event name, event id,  Participants, winners
// Sign up, start, conclude, no rules in the events, some preset events you can put in your own or make your own presets can be sorted by equipment and no equipment

// Scoreboard - individual board and team board if there are teams 

// Event schedule - lists events

// Participant - name, score, team (optional)

// We need a system to just scan something to the event organizer doesnt have to declare winners the just scan something and get points the even organizer can fix the points but we want that to basically never happen
// Maybe a qr code that the even organizer has but thats so difficult if theres TONS of winners...