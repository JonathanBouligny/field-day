using System;
using field_day.ApplicationCore;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using LaunchDarkly.Sdk.Server.Interfaces;
using LaunchDarkly.Sdk;

namespace field_day.Functions;

public class DailyStatusReport
{
    private readonly ILogger _logger;
    private readonly IFieldDayService _fieldDayService;
    private readonly IEmailSender _emailSender;
    private readonly IConfiguration _configuration;
    private readonly ITemplateStore _templateStore;
    private readonly ILdClient _ldClient;

    public DailyStatusReport(IFieldDayService fieldDayService,
                             IEmailSender emailSender,
                             ILogger<DailyStatusReport> logger,
                             IConfiguration configuration,
                             ITemplateStore templateStore,
                             ILdClient ldClient)
    {
        _fieldDayService = fieldDayService;
        _emailSender = emailSender;
        _logger = logger;
        _configuration = configuration;
        _ldClient = ldClient;
        _templateStore = templateStore;
    }

    [Function("DailyStatusReport")]
    public async Task Run([TimerTrigger("0 0 9 * * *")] TimerInfo myTimer)
    {
        Context context = Context.New("daily-status-report-function");

        if (!_ldClient.BoolVariation("daily-status-report-enabled", context, true))
        {
            _logger.LogInformation("Daily status report disabled by flag");
            return;
        }

        string to = _configuration["ReportRecipient"] ?? throw new InvalidOperationException("ReportRecipient configuration value not set.");

        List<FieldDay> errored = await _fieldDayService.GetByStatusAsync(FieldDayStatus.Error);
        _logger.LogInformation("Found {Count} field days in Error", errored.Count);

        string subject = "Number of errors " + errored.Count;

        string version = _ldClient.StringVariation("status-report-template", context, "v1");
        _logger.LogInformation("Using status report template version {version}", version);
        string template = await _templateStore.GetAsync("status-report", version);
        string body = template.Replace("{Count}", errored.Count.ToString()).Replace("{Ids}", string.Join(",", errored.Select(f => f.id)));

        await _emailSender.SendAsync(to, subject, body);
    }
}