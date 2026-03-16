public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string body);
    Task<IEnumerable<EmailMessage>> GetInboxAsync();
}

public class EmailMessage
{
    public string? Subject { get; set; }
    public string? Body { get; set; }
    public string? From { get; set; }
}
