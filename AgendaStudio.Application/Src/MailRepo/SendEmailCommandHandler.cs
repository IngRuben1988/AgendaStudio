public class SendEmailCommandHandler
{
    private readonly IEmailService _emailService;

    public SendEmailCommandHandler(IEmailService emailService)
    {
        _emailService = emailService;
    }

    public async Task Handle(string to, string subject, string body)
    {
        await _emailService.SendEmailAsync(to, subject, body);
    }
}
