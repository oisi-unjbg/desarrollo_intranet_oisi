using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using AKDEMIC.LAURASSIA.Services.Email.Models;
using MailKit.Net.Smtp;
using MimeKit;
using MimeKit.Text;
using System.Collections.Generic;
using AKDEMIC.LAURASSIA.Helpers;

namespace AKDEMIC.LAURASSIA.Services.Email
{
    public class EmailSender : IEmailSender
    {
        private EmailConfig _emailConfig;

        public EmailSender(IOptions<EmailConfig> emailConfig)
        {
            //_emailConfig = emailConfig.Value;
            _emailConfig = new EmailConfig();

            _emailConfig.LocalDomain = "Aula Virtual";
            _emailConfig.MailServerAddress = "smtp.gmail.com";
            _emailConfig.MailServerPort = "587";

            {
                _emailConfig.FromAddress = CORE.Helpers.ConstantHelpers.Institution.SupportEmail[CORE.Helpers.ConstantHelpers.GENERAL.Institution.Value];
                _emailConfig.UserPassword = CORE.Helpers.ConstantHelpers.Institution.SupportEmailPassword[CORE.Helpers.ConstantHelpers.GENERAL.Institution.Value];
                _emailConfig.FromName = CORE.Helpers.ConstantHelpers.Institution.SupportEmailName[CORE.Helpers.ConstantHelpers.GENERAL.Institution.Value];
            }

            _emailConfig.UserEmailAddress = _emailConfig.FromAddress;
        }

        public Task SendEmailAsync(string email, string subject, string message)
        {
            try
            {
                var emailMessage = new MimeMessage();

                emailMessage.From.Add(new MailboxAddress(ConstantHelpers.SUPPORT_NAME, ConstantHelpers.SUPPORT_EMAIL));
                if (!string.IsNullOrEmpty(email))
                {
                    emailMessage.To.Add(new MailboxAddress("", email));
                }
                emailMessage.Subject = subject;
                emailMessage.Body = new TextPart(TextFormat.Html) { Text = message };

                var client = new SmtpClient();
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

                emailMessage.From.Add(new MailboxAddress(ConstantHelpers.SUPPORT_NAME, ConstantHelpers.SUPPORT_EMAIL));
                foreach (var item in email)
                {
                    emailMessage.To.Add(new MailboxAddress("", item));
                }
                emailMessage.Subject = subject;
                emailMessage.Body = new TextPart(TextFormat.Html) { Text = message };

                var client = new SmtpClient();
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

                emailMessage.From.Add(new MailboxAddress(ConstantHelpers.SUPPORT_NAME, ConstantHelpers.SUPPORT_EMAIL));
                foreach (var item in email)
                {
                    emailMessage.To.Add(new MailboxAddress("", item));
                }
                emailMessage.Subject = subject;
                emailMessage.Body = new TextPart(TextFormat.Html) { Text = message };

                var client = new SmtpClient();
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
                emailMessage.Cc.Add(new MailboxAddress(ConstantHelpers.SUPPORT_NAME, ConstantHelpers.SUPPORT_EMAIL));
                emailMessage.Cc.Add(new MailboxAddress(from, emailFrom));
                foreach (var item in email)
                {
                    emailMessage.Bcc.Add(new MailboxAddress("", item));
                }
                emailMessage.Subject = subject;
                emailMessage.Body = new TextPart(TextFormat.Html) { Text = message };

                var client = new SmtpClient();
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
    }
}
