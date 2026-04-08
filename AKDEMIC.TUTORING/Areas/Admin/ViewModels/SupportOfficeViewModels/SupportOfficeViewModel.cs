using AKDEMIC.TUTORING.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TUTORING.Areas.Admin.ViewModels.SupportOfficeViewModels
{
    public class SupportOfficeViewModel
    {
        [Display(Name = "Id")]
        public Guid? Id { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre", Prompt = "Nombre")]
        public string Name { get; set; }
    }
}
