using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using AKDEMIC.JOBEXCHANGE.Services.Email.Models;
using AKDEMIC.JOBEXCHANGE.Helpers;
using System.Net.Mail;
using System.Net;

namespace AKDEMIC.JOBEXCHANGE.Services.Email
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
            var senderEmail = ConstantHelpers.Institution.SupportEmail[ConstantHelpers.GENERAL.Institution.Value];
            var senderEmailPassword = ConstantHelpers.Institution.SupportEmailPassword[ConstantHelpers.GENERAL.Institution.Value];
            var mailMessage = new MailMessage
            {
                From = new MailAddress(senderEmail, ConstantHelpers.Project.NAME)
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

        public Task SendEmailAsync(string[] email, string subject, string message)
        {
            var senderEmail = ConstantHelpers.Institution.SupportEmail[ConstantHelpers.GENERAL.Institution.Value];
            var senderEmailPassword = ConstantHelpers.Institution.SupportEmailPassword[ConstantHelpers.GENERAL.Institution.Value];

            var mailMessage = new MailMessage
            {
                From = new MailAddress(senderEmail, ConstantHelpers.Project.NAME)
            };

            foreach (var item in email)
            {
                mailMessage.To.Add(new MailAddress(item));
            }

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

        public Task SendEmailAsync(List<string> email, string subject, string message, bool hidenCopy = false)
        {
            var senderEmail = ConstantHelpers.Institution.SupportEmail[ConstantHelpers.GENERAL.Institution.Value];
            var senderEmailPassword = ConstantHelpers.Institution.SupportEmailPassword[ConstantHelpers.GENERAL.Institution.Value];

            var mailMessage = new MailMessage
            {
                From = new MailAddress(senderEmail, ConstantHelpers.Project.NAME)
            };

            if (hidenCopy)
            {
                foreach (var item in email)
                {
                    mailMessage.Bcc.Add(new MailAddress(item));
                }
            }
            else
            {
                foreach (var item in email)
                {
                    mailMessage.To.Add(new MailAddress(item));
                }
            }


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
        public Task SendEmailAsync(List<string> email, string subject, string from, string emailFrom, string message)
        {
            var senderEmail = ConstantHelpers.Institution.SupportEmail[ConstantHelpers.GENERAL.Institution.Value];
            var senderEmailPassword = ConstantHelpers.Institution.SupportEmailPassword[ConstantHelpers.GENERAL.Institution.Value];

            var mailMessage = new MailMessage
            {
                From = new MailAddress(senderEmail, ConstantHelpers.Project.NAME)
            };

            foreach (var item in email)
            {
                mailMessage.To.Add(new MailAddress("", item));
            }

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

        public async Task SendEmailCompanyConfirmationAsync(string email , string url)
        {
            string projectName = ConstantHelpers.Project.NAME;

            await SendEmailAsync(email, $"NOTIFICACIÓN CREACIÓN DE USUARIO EMPRESA - {projectName}", EmailHelper.CompanyRegisterConfirmation(url));
        }

        public async Task SendEmailCompanyRegisterRequestAsync(string email, string url, string callbackUrl)
        {
            string projectName = ConstantHelpers.Project.NAME;

            await SendEmailAsync(email, $"REGISTRO DE EMPRESA EN - {projectName}", EmailHelper.CompanyRegister(url ,callbackUrl));
        }

        public async Task SendEmailPasswordRecoveryAsync(string email, string url, string callbackUrl)
        {
            string projectName = ConstantHelpers.Project.NAME;

            await SendEmailAsync(email, $"RECUPERAR CONTRASEÑA EN - {projectName}", EmailHelper.ForgotPassword(url, callbackUrl));
        }

        public async Task SendEmailSurveyUserAsync(string email,string url)
        {
            string projectName = ConstantHelpers.Project.NAME;

            await SendEmailAsync(email, $"ENCUESTA GENERADA EN - {projectName}", EmailHelper.SurveyEmail(url));
        }

        public async Task SendEmailSurveyUserAsync(List<string> email , string url)
        {
            string projectName = ConstantHelpers.Project.NAME;

            await SendEmailAsync(email , $"ENCUESTA GENERADA EN - {projectName}", EmailHelper.SurveyEmail(url),true);
        }
    }
}
