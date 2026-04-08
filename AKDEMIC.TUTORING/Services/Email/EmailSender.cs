using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using AKDEMIC.TUTORING.Services.Email.Models;
using AKDEMIC.TUTORING.Helpers;
using System.Net.Mail;
using System.Net;

namespace AKDEMIC.TUTORING.Services.Email
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string message)
        {
            var senderEmail = ConstantHelpers.Institution.SupportEmail[ConstantHelpers.GENERAL.Institution.Value];
            var senderEmailPassword = ConstantHelpers.Institution.SupportEmailPassword[ConstantHelpers.GENERAL.Institution.Value];

            var mailMessage = new MailMessage
            {
                From = new MailAddress(senderEmail, "Sistema de Gestión de Tutoría")
            };

            mailMessage.To.Add(new MailAddress(email));
            mailMessage.Subject = subject;
            mailMessage.Body = message;
            mailMessage.IsBodyHtml = true;

            using (var client = new SmtpClient("smtp.gmail.com", 587))
            {
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(mailMessage.From.Address, senderEmailPassword);
                client.EnableSsl = true;
                client.Send(mailMessage);
            }

            return Task.CompletedTask;
        }

        public async Task SendEmailConfirmUserAsync(string email, string callbackUrl)
        {
            await SendEmailAsync(email, "Confirmación de Correo Electrónico", EmailHelper.ConfirmUserEmail(callbackUrl));
        }

        public async Task SendEmailInterestGroupAsync(string email, string member, string interestGroup)
        {
            var callbackUrl = "https://akdemic-ginteres.azurewebsites.net";
            await SendEmailAsync(email, $"Nuevo Grupo de Interés", EmailHelper.InterestGroupEmail(member, interestGroup, callbackUrl));
        }

        public async Task SendEmailRecoverPasswordAsync(string email, string user, string callbackUrl)
        {
            await SendEmailAsync(email, "Recuperar Contraseña", EmailHelper.RecoveryPasswordEmail(user, callbackUrl));
        }
        public async Task SendEmailTutorToTutoringStudentAsync(string email, string tutoring, string tutor, string subject, string message)
        {
            await SendEmailAsync(email, subject, EmailHelper.TutorToTutoringStudent(tutoring, tutor, message));
        }
        public async Task SendSurveyAsync(string email, string member)
        {
            var callbackUrl = "https://akdemic-ginteres.azurewebsites.net";
            await SendEmailAsync(email, "Nueva Encuesta", EmailHelper.SurveyEmail(member, callbackUrl));
        }
    }
}
