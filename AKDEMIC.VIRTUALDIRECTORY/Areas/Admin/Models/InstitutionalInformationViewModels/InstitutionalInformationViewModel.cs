using AKDEMIC.CORE.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.VIRTUALDIRECTORY.Areas.Admin.Models.InstitutionalInformationViewModels
{
    public class InstitutionalInformationViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Id")]
        public Guid Id { get; set; }

        public InstitutionalInformationFieldsViewModel Fields { get; set; }
    }
}
