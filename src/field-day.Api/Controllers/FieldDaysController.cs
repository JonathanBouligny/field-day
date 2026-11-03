using Microsoft.AspNetCore.Mvc;
using field_day.Core;

namespace field_day.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FieldDaysController : ControllerBase
{
    private static readonly List<FieldDay> _fieldDays = new();

    [HttpPost]
    public ActionResult<FieldDay> CreateFieldDay(DateOnly date, FieldDayStatus status)
    {
        FieldDay f = new(date, status);

        _fieldDays.Add(f);
        return Ok(f);
    }

    [HttpGet]
    public ActionResult<List<FieldDay>> GetFieldDays()
    {
        return _fieldDays;
    }
}
