using Microsoft.AspNetCore.Mvc;
using field_day.ApplicationCore;
using LaunchDarkly.Sdk.Server.Interfaces;
using LaunchDarkly.Sdk;
using field_day.Api.Models;
using Microsoft.AspNetCore.Authorization;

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

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<FieldDay>> CreateFieldDay(CreateFieldDayRequest request)
    {
        FieldDay f = await _fieldDays.CreateAsync(request.date, request.status);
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
    [Authorize]
    public async Task<ActionResult<List<FieldDay>>> GetFieldDaysByStatus(FieldDayStatus status)
    {
        var context = Context.Builder(User.Identity?.Name ?? "anonymous")
            .Set("role", User.IsInRole("admin") ? "admin" : "staff")
            .Set("teamId", User.FindFirst("teamId")?.Value ?? "")
            .Build();
        // The targeting rules (admin, allowed teams, fallthrough) live in the LaunchDarkly
        // dashboard. The code describes the caller and asks the flag. The `false` fallback is
        // only served when evaluation itself fails, for example an unknown flag key.
        if (!_ldclient.BoolVariation("status-filter", context, false)) return NotFound();
        return Ok(await _fieldDays.GetByStatusAsync(status));
    }
}
