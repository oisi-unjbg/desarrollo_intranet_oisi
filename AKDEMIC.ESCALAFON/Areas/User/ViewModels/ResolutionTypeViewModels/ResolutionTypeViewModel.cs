using AKDEMIC.ESCALAFON.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ESCALAFON.Areas.User.ViewModels.ResolutionTypeViewModels
{
    public class ResolutionTypeViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [StringLength(maximumLength: 100, MinimumLength = 1, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.STRING_LENGTH)]
        [Display(Name = "Name", Prompt = "Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [StringLength(maximumLength: 300, MinimumLength = 1, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.STRING_LENGTH)]
        [Display(Name = "Description", Prompt = "Description")]
        public string Description { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Range(ConstantHelpers.STATES.INACTIVE, ConstantHelpers.STATES.ACTIVE, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.RANGE)]
        [Display(Name = "Status", Prompt = "Status")]
        public byte Status { get; set; }
    }
}
