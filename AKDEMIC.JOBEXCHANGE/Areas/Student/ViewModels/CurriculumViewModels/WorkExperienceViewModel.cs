using AKDEMIC.JOBEXCHANGE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.JOBEXCHANGE.Areas.Student.ViewModels.CurriculumViewModels
{
    public class WorkExperienceViewModel
    {
        public Guid Id { get; set; }
        public Guid Enterprise { get; set; }
        public string Position { get; set; }
        public string Area { get; set; }
        public string Description { get; set; }
        public bool CurrentWork { get; set; }
        public bool IsPrivate { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string OtherCompany { get; set; }
        [DataType(DataType.Upload)]
        [Extensions("pdf,docx,doc,dotx,dot", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.FILE_EXTENSIONS)]
        [Display(Name = "Curriculum")]
        public IFormFile Document { get; set; }
    }
}
