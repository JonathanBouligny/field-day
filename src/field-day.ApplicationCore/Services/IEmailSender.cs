namespace field_day.ApplicationCore;

public interface IEmailSender
{
    public Task SendAsync(string to, string subject, string body);
}