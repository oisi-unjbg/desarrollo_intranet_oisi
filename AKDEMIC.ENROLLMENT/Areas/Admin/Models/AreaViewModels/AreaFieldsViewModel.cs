using System.ComponentModel.DataAnnotations;
using AKDEMIC.ENROLLMENT.Helpers;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.AreaViewModels
{
    public class AreaFieldsViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre")]
        public string Name { get; set; }

        public bool IsSpecialty { get; set; }
    }
}
