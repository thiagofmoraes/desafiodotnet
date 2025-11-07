using backend.Services;
using System.Threading.Tasks;

namespace backend.Tests
{
    public class TestEmailService : IEmailService
    {
        public bool EmailWasSent { get; private set; } = false;
        public string? LastRecipient { get; private set; }
        public string? LastSubject { get; private set; }

        public Task SendEmailAsync(string to, string subject, string body)
        {
            EmailWasSent = true;
            LastRecipient = to;
            LastSubject = subject;
            
            return Task.CompletedTask; 
        }
    }
}