using Microsoft.AspNetCore.Mvc;
using field_day.Core;
using field_day.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace field_day.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FieldDaysController : ControllerBase
{
    private readonly FieldDayContext _fieldDays;

    public FieldDaysController(FieldDayContext fieldDays)
    {
        this._fieldDays = fieldDays;
    }

    [HttpPost]
    public async Task<ActionResult<FieldDay>> CreateFieldDay(DateOnly date, FieldDayStatus status)
    {
        FieldDay f = new(date, status);
        _fieldDays.fieldDays.Add(f);
        await _fieldDays.SaveChangesAsync();
        return Ok(f);
    }

    [HttpGet]
    public async Task<ActionResult<List<FieldDay>>> GetFieldDays()
    {
        return await _fieldDays.fieldDays.ToListAsync();
    }
}
