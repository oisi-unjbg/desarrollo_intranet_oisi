using AKDEMIC.TUTORING.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TUTORING.Areas.Coordinator.ViewModels.TutorTutoringStudentViewModels
{
    public class TutorTutoringStudentViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Periodo")]
        public Guid TermId { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Tutor")]
        public string TutorId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Tutorados")]
        public IEnumerable<Guid> TutoringStudentIds { get; set; }

    }
}
