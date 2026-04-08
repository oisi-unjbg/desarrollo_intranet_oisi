using System.Collections.Generic;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Services.Email
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string email, string subject, string message);
        Task SendEmailAsync(string[] email, string subject, string message);
        Task SendEmailAsync(List<string> email, string subject, string message);
        Task SendEmailAsync(List<string> email, string subject, string from, string emailFrom, string message);
        Task SendEmailInterestGroupAsync(string email, string member,string interestGroup);
        Task SendEmailRecoverPasswordAsync(string email, string user,string callbackUrl);
        Task SendEmailConfirmUserAsync(string email, string callbackUrl);
        Task SendSurveyAsync(string email,string member);
        Task SendEmailTutorToTutoringStudentAsync(string email, string tutoring, string tutor, string subject, string message);
    }
}
