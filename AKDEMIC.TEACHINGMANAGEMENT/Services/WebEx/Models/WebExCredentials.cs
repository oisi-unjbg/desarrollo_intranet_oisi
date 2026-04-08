using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Services.WebEx.Models
{
    public class WebExCredentials
    {
        public List<WebExCredential> Configs { get; set; }
    }
    public class WebExCredential
    {
        public string Institution { get; set; }
        public string WebExId { get; set; }
        public string Password { get; set; }
        public string SiteName { get; set; }
    }
}
