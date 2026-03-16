using MailKit.Net.Smtp;
using MailKit.Net.Imap;
using MailKit.Security;
using MimeKit;
using MailKit;

public class MailKitEmailService : IEmailService
{
    public async Task SendEmailAsync(string to, string subject, string body)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("Ruben", "tu_correo@gmail.com"));
        message.To.Add(new MailboxAddress("", to));
        message.Subject = subject;
        message.Body = new TextPart("plain") { Text = body };

        using var client = new SmtpClient();
        await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
        // Autenticación con OAuth2 o credenciales
        await client.AuthenticateAsync("tu_correo@gmail.com", "TOKEN");
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }

    public async Task<IEnumerable<EmailMessage>> GetInboxAsync()
    {
        var emails = new List<EmailMessage>();
        using var client = new ImapClient();
        await client.ConnectAsync("imap.gmail.com", 993, SecureSocketOptions.SslOnConnect);
        await client.AuthenticateAsync("tu_correo@gmail.com", "TOKEN");

        var inbox = client.Inbox;
        await inbox.OpenAsync(FolderAccess.ReadOnly);

        foreach (var uid in inbox.Search(MailKit.Search.SearchQuery.All))
        {
            var msg = await inbox.GetMessageAsync(uid);
            emails.Add(new EmailMessage
            {
                Subject = msg.Subject,
                Body = msg.TextBody,
                From = msg.From.ToString()
            });
        }

        await client.DisconnectAsync(true);
        return emails;
    }
}
