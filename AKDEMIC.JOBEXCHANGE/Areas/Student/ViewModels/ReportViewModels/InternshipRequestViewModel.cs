using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.JOBEXCHANGE.Areas.Student.ViewModels.ReportViewModels
{
    public class InternshipRequestViewModel
    {
        public Guid Id { get; set; }
        public Guid StudentExperienceId { get; set; }
        public string Description { get; set; }
        [DataType(DataType.Upload)]
        [Extensions("pdf,docx,doc,dotx,dot", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.FILE_EXTENSIONS)]
        [Display(Name = "Documento de incubación")]
        public IFormFile Document { get; set; }
        public bool IsActive { get; set; }
        [Required]
        public int ConvalidationType { get; set; }
    }
}
