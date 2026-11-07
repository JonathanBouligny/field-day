using Microsoft.AspNetCore.Mvc;
using field_day.ApplicationCore;

namespace field_day.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FieldDaysController : ControllerBase
{
    private readonly IFieldDayService _fieldDays;
    private readonly ILogger<FieldDaysController> _logger;

    public FieldDaysController(IFieldDayService fieldDays, ILogger<FieldDaysController> logger)
    {
        this._fieldDays = fieldDays;
        this._logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<FieldDay>> CreateFieldDay(DateOnly date, FieldDayStatus status)
    {
        FieldDay f = await _fieldDays.CreateAsync(date, status);
        return CreatedAtAction(nameof(GetFieldDay), new { id = f.id }, f);
    }

    [HttpGet]
    public async Task<ActionResult<List<FieldDay>>> GetFieldDays()
    {
        return Ok(await _fieldDays.GetAllAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<FieldDay>> GetFieldDay(Guid id)
    {
        var f = await _fieldDays.GetByIdAsync(id);
        if (f is null) return NotFound();
        return Ok(f);
    }
}
