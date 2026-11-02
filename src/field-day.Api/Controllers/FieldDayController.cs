using Microsoft.AspNetCore.Mvc;

namespace field_day.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class FieldDayController : ControllerBase
{
    [HttpPost("CreateFieldDay")]
    public FieldDay CreateFieldDay(DateOnly date)
    {
        return new FieldDay(date);
    }
}

// Ok so for the controller for a field day i need to register a field day like im getting the big event
