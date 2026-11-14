namespace field_day.Api.Models;

using field_day.ApplicationCore;

public record CreateFieldDayRequest(DateOnly date, FieldDayStatus status);
