using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.LAURASSIA.ViewModels.Support
{
    public class ResponseConsultViewModel
    {
        public Guid ConsultId { get; set; }
        public String Subject { get; set; }
        public String Message { get; set; }
        public String Phone { get; set; }
        public String Attachment { get; set; }
        public String DateTimeCreated { get; set; }
        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public String Response { get; set; }
        public bool Status { get; set; }
    }
}
