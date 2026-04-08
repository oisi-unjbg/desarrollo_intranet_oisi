using AKDEMIC.PREUNIVERSITARY.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Teacher.ViewModels.PreuniversitaryAssistanceViewModels
{
    public class PreuniversitaryAssistanceViewModel
    {
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Tema")]
        public Guid TemaryId { get; set; }

        public IEnumerable<PreuniversitaryUserGroupViewModel> UserGroups { get; set; }
    }
}
