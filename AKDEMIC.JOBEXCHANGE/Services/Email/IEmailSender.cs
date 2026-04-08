using System.Collections.Generic;
using System.Threading.Tasks;

namespace AKDEMIC.JOBEXCHANGE.Services.Email
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string email, string subject, string message);
        Task SendEmailAsync(string[] email, string subject, string message);
        Task SendEmailAsync(List<string> email, string subject, string message , bool hidenCopy = false);
        Task SendEmailAsync(List<string> email, string subject, string from, string emailFrom, string message);

        //Extended
        Task SendEmailSurveyUserAsync(string email, string url);
        Task SendEmailSurveyUserAsync(List<string> email ,string url);
        Task SendEmailPasswordRecoveryAsync(string email, string url , string callbackUrl);
        Task SendEmailCompanyConfirmationAsync(string email, string url);
        Task SendEmailCompanyRegisterRequestAsync(string email, string url, string callbackUrl);
    }
}
