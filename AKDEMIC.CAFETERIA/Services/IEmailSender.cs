using System.Threading.Tasks;

namespace AKDEMIC.CAFETERIA.Services
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string email, string subject, string message);
    }
}
