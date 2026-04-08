using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.ApplicationTermViewModels
{
    public class ApplicationTermViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = CORE.Helpers.ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Id")]
        public Guid Id { get; set; }

        public ApplicationTermFieldsViewModel Fields { get; set; }
    }
}
