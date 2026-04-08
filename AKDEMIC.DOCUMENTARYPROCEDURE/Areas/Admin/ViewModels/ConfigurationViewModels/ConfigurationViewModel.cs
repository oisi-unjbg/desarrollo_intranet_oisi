using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.ConfigurationViewModels
{
    public class ConfigurationViewModel
    {
        public bool DerivationType { get; set; }
        public bool HasPayment { get; set; }
        public int DurationInternalProcedure { get; set; }

        public string DocumentReceptionStartTime { get; set; }
        public string DocumentReceptionEndTime { get; set; }

        public string EmailUserName { get; set; }
        public string EmailPassword { get; set; }
        public string EmailSmtpDomain { get; set; }
        public int EmailSmtpPort { get; set; }

        public string ExternalUserTermsAndConditions { get; set; }
        public string ExternalUserRegisterMessage { get; set; }

        public byte? ProcedurePaymentType { get; set; }
        public byte? ProcedurePreviousPaymentType { get; set; }

        public bool EnabledTupa { get; set; }
        public bool Tupa_Readonly { get; set; }

        public string DocumentaryProcedureLoginBackgroundImagePath { get; set; }

        public decimal ProcedureMaxFileSizeMB { get; set; }

        [Display(Name = "Imagen de fondo del Login")]
        public IFormFile DocumentaryProcedureLoginBackgroundImage { get; set; }
    }
}
