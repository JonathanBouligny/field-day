using Microsoft.Extensions.Logging;

namespace field_day.Infrastructure;

using field_day.ApplicationCore;

public class LoggingEmailSender : IEmailSender
{
    private readonly ILogger<LoggingEmailSender> _logger;
    public LoggingEmailSender(ILogger<LoggingEmailSender> logger)
    {
        this._logger = logger;
    }

    public Task SendAsync(string to, string subject, string body)
    {
        _logger.Log(LogLevel.Information, "{to}, {subject}, {body}", to, subject, body);
        return Task.CompletedTask;
    }
}