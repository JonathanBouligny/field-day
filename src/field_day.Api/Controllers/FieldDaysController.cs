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
        var teamId = User.FindFirst("teamId")?.Value;
        var context = Context.Builder(User.Identity?.Name ?? "anonymous")
            .Set("role", User.IsInRole("admin") ? "admin" : "staff")
            .Set("teamId", teamId ?? "")
            .Build();
        // So we get a json variation thats an ld value in the context we created and the default value is an Array
        // Then we convert the LdValue Array to a list of strings, So the empty list means no ones allowed
        // global switch
        // The default here only happens where the flag cant be evluated at all like a mispelled key or the store is empty. Nothing in the testing hits this.
        if (!_ldclient.BoolVariation("status-filter", context, false)) return NotFound();
        var teams = _ldclient.JsonVariation("status-filter-teams", context, LdValue.ArrayOf()).AsList(LdValue.Convert.String);
        // team switch
        if (teamId is null || !teams.Contains(teamId)) return NotFound();
        return Ok(await _fieldDays.GetByStatusAsync(status));
    }
}
