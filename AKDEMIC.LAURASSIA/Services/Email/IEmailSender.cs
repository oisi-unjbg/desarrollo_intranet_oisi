using System.Collections.Generic;
using System.Threading.Tasks;

namespace AKDEMIC.LAURASSIA.Services.Email
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string email, string subject, string message);
        Task SendEmailAsync(string[] email, string subject, string message);
        Task SendEmailAsync(List<string> email, string subject, string message);
        Task SendEmailAsync(List<string> email, string subject, string from, string emailFrom, string message);
    }
}
