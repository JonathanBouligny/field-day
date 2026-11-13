namespace field_day.Models;

using field_day.ApplicationCore;

public record CreateFieldDayRequest(DateOnly date, FieldDayStatus status);
