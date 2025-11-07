namespace backend.Services
{
    public class EmailService : IEmailService
    {
        private readonly string _txtEmail = "emails.txt";

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var emailContent = $@"=================================================
            To: {to}
            Subject: {subject}
            Body:
            {body}
            =================================================

            ";

            await File.AppendAllTextAsync(_txtEmail, emailContent);
        }
    }
}