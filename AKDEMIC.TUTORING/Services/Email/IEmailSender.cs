using System.Collections.Generic;
using System.Threading.Tasks;

namespace AKDEMIC.TUTORING.Services.Email
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string email, string subject, string message);
        Task SendEmailInterestGroupAsync(string email, string member,string interestGroup);
        Task SendEmailRecoverPasswordAsync(string email, string user,string callbackUrl);
        Task SendEmailConfirmUserAsync(string email, string callbackUrl);
        Task SendSurveyAsync(string email,string member);
        Task SendEmailTutorToTutoringStudentAsync(string email, string tutoring, string tutor, string subject, string message);
    }
}
