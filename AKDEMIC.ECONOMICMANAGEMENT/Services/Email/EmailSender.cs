using MimeKit;
using MimeKit.Text;
using Microsoft.Extensions.Options;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using AKDEMIC.ECONOMICMANAGEMENT.Services.Email.Models;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;

namespace AKDEMIC.ECONOMICMANAGEMENT.Services.Email
{
    public class EmailSender : IEmailSender
    {
        private readonly EmailConfig _emailConfig;

        public EmailSender(IOptions<EmailConfig> emailConfig)
        {
            _emailConfig = emailConfig.Value;
        }

        public Task SendEmailAsync(string email, string subject, string message)
        {
            try
            {
                var emailMessage = new MimeMessage();

                emailMessage.From.Add(new MailboxAddress("Sistema de Gestión Económica y Financiera", "noreply@gmail.com"));
                emailMessage.To.Add(new MailboxAddress("", email));
                emailMessage.Cc.Add(new MailboxAddress(_emailConfig.FromName, _emailConfig.FromAddress));
                emailMessage.Subject = subject;
                emailMessage.Body = new TextPart(TextFormat.Html) { Text = message };

                var client = new MailKit.Net.Smtp.SmtpClient();
                var action = Task.Run(async () =>
                {
                    await client.ConnectAsync(_emailConfig.MailServerAddress, Convert.ToInt32(_emailConfig.MailServerPort));
                    await client.AuthenticateAsync(_emailConfig.UserEmailAddress, _emailConfig.UserPassword);
                    await client.SendAsync(emailMessage);
                    await client.DisconnectAsync(true);
                });
                return action;
            }
            catch (Exception)
            {
                return Task.CompletedTask;
            }

        }

        public Task SendEmailAsync(string[] email, string subject, string message)
        {
            try
            {
                var emailMessage = new MimeMessage();

                emailMessage.From.Add(new MailboxAddress("Sistema de Gestión Económica y Financiera", "enchufatest@gmail.com"));
                emailMessage.Cc.Add(new MailboxAddress(_emailConfig.FromName, _emailConfig.FromAddress));
                foreach (var item in email)
                {
                    emailMessage.To.Add(new MailboxAddress("", item));
                }
                emailMessage.Subject = subject;
                emailMessage.Body = new TextPart(TextFormat.Html) { Text = message };

                var client = new MailKit.Net.Smtp.SmtpClient();
                var action = Task.Run(async () =>
                {
                    await client.ConnectAsync(_emailConfig.MailServerAddress, Convert.ToInt32(_emailConfig.MailServerPort));
                    await client.AuthenticateAsync(_emailConfig.UserEmailAddress, _emailConfig.UserPassword);
                    await client.SendAsync(emailMessage);
                    await client.DisconnectAsync(true);
                });
                return action;
            }
            catch (Exception)
            {
                return Task.CompletedTask;
            }

        }

        public Task SendEmailAsync(List<string> email, string subject, string message)
        {
            try
            {
                var emailMessage = new MimeMessage();

                emailMessage.From.Add(new MailboxAddress("Sistema de Gestión Económica y Financiera", "enchufatest@gmail.com"));
                emailMessage.Cc.Add(new MailboxAddress(_emailConfig.FromName, _emailConfig.FromAddress));
                foreach (var item in email)
                {
                    emailMessage.To.Add(new MailboxAddress("", item));
                }
                emailMessage.Subject = subject;
                emailMessage.Body = new TextPart(TextFormat.Html) { Text = message };

                var client = new MailKit.Net.Smtp.SmtpClient();
                var action = Task.Run(async () =>
                {
                    await client.ConnectAsync(_emailConfig.MailServerAddress, Convert.ToInt32(_emailConfig.MailServerPort));
                    await client.AuthenticateAsync(_emailConfig.UserEmailAddress, _emailConfig.UserPassword);
                    await client.SendAsync(emailMessage);
                    await client.DisconnectAsync(true);
                });
                return action;
            }
            catch (Exception)
            {
                return Task.CompletedTask;
            }

        }
        public Task SendEmailAsync(List<string> email, string subject, string from, string emailFrom, string message)
        {
            try
            {
                var emailMessage = new MimeMessage();

                emailMessage.From.Add(new MailboxAddress(from, emailFrom));
                emailMessage.Cc.Add(new MailboxAddress(_emailConfig.FromName, _emailConfig.FromAddress));
                emailMessage.From.Add(new MailboxAddress("Sistema de Gestión Económica y Financiera", "enchufatest@gmail.com"));

                foreach (var item in email)
                {
                    emailMessage.To.Add(new MailboxAddress("", item));
                }
                emailMessage.Subject = subject;
                emailMessage.Body = new TextPart(TextFormat.Html) { Text = message };

                var client = new MailKit.Net.Smtp.SmtpClient();
                var action = Task.Run(async () =>
                {
                    await client.ConnectAsync(_emailConfig.MailServerAddress, Convert.ToInt32(_emailConfig.MailServerPort));
                    await client.AuthenticateAsync(_emailConfig.UserEmailAddress, _emailConfig.UserPassword);
                    await client.SendAsync(emailMessage);
                    await client.DisconnectAsync(true);
                });
                return action;
            }
            catch (Exception)
            {
                return Task.CompletedTask;
            }

        }

        public async Task SendEmailConfirmUserAsync(string email,string callbackUrl)
        {
            await SendEmailAsync(email, "Confirmación de Correo Electrónico", EmailHelper.ConfirmUserEmail(callbackUrl));
        }

        public async Task SendEmailInterestGroupAsync(string email, string member,string interestGroup)
        {
            var callbackUrl = "https://akdemic-ginteres.azurewebsites.net";
            await SendEmailAsync(email, $"Nuevo Grupo de Interés", EmailHelper.InterestGroupEmail(member, interestGroup, callbackUrl));
        }

        public async Task SendEmailRecoverPasswordAsync(string email, string user,string callbackUrl)
        {
            await SendEmailAsync(email, "Recuperar Contraseña", EmailHelper.RecoveryPasswordEmail(user, callbackUrl));
        }
        public async Task SendEmailTutorToTutoringStudentAsync(string email, string tutoring, string tutor, string subject, string message)
        {
            await SendEmailAsync(email, subject, EmailHelper.TutorToTutoringStudent(tutoring, tutor, message));
        }
        public async Task SendSurveyAsync(string email,string member)
        {
            var callbackUrl = "https://akdemic-ginteres.azurewebsites.net";
            await SendEmailAsync(email,"Nueva Encuesta",EmailHelper.SurveyEmail(member,callbackUrl));
        }
    }
}
