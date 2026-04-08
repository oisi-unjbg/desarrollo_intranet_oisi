using System;

namespace AKDEMIC.ECONOMICMANAGEMENT.Services.Email.Models
{
    public class EmailConfig
    {
        public String FromName { get; set; }
        public String FromAddress { get; set; }
        public String LocalDomain { get; set; }
        public String MailServerAddress { get; set; }
        public String MailServerPort { get; set; }
        public String UserEmailAddress { get; set; }
        public String UserPassword { get; set; }
    }
}
