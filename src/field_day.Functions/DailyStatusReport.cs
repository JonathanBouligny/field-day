using System;
using field_day.ApplicationCore;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;

namespace field_day.Functions;

public class DailyStatusReport
{
    private readonly ILogger _logger;
    private readonly IFieldDayService _fieldDayService;
    private readonly IEmailSender _emailSender;
    private readonly IConfiguration _configuration;

    public DailyStatusReport(IFieldDayService fieldDayService, IEmailSender emailSender, ILogger<DailyStatusReport> logger, IConfiguration configuration)
    {
        _fieldDayService = fieldDayService;
        _emailSender = emailSender;
        _logger = logger;
        _configuration = configuration;
    }

    [Function("DailyStatusReport")]
    public async Task Run([TimerTrigger("0 0 9 * * *", RunOnStartup = true)] TimerInfo myTimer)
    {
        string to = _configuration["ReportRecipient"] ?? throw new InvalidOperationException("ReportRecipient configuration value not set.");

        List<FieldDay> errored = await _fieldDayService.GetByStatusAsync(FieldDayStatus.Error);
        _logger.Log(LogLevel.Information, "Found {Count} field days in Error", errored.Count);

        string subject = "Number of errors " + errored.Count;
        string body = string.Join(", ", errored.Select(f => f.id));
        await _emailSender.SendAsync(to, subject, body);
    }
}