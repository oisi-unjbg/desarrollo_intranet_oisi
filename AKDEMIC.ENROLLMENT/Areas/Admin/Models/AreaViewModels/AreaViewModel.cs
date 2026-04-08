using AKDEMIC.ENROLLMENT.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.AreaViewModels
{
    public class AreaViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Id")]
        public Guid Id { get; set; }

        public AreaFieldsViewModel Fields { get; set; }
    }
}
