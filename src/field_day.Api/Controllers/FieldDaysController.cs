using Microsoft.AspNetCore.Mvc;
using field_day.ApplicationCore;
using LaunchDarkly.Sdk.Server.Interfaces;
using LaunchDarkly.Sdk;

namespace field_day.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FieldDaysController : ControllerBase
{
    private readonly IFieldDayService _fieldDays;
    private readonly ILogger<FieldDaysController> _logger;
    private readonly ILdClient _ldclient;

    public FieldDaysController(IFieldDayService fieldDays, ILogger<FieldDaysController> logger, ILdClient ldClient)
    {
        this._fieldDays = fieldDays;
        this._logger = logger;
        this._ldclient = ldClient;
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

    [HttpGet("status/{status}")]
    public async Task<ActionResult<List<FieldDay>>> GetFieldDaysByStatus(FieldDayStatus status)
    {
        var context = Context.New("field-day-api");

        if (!_ldclient.BoolVariation("status-filter", context, false)) return NotFound();
        return Ok(await _fieldDays.GetByStatusAsync(status));
    }
}
