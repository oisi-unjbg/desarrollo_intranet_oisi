using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CurriculumViewModels
{
    public class AddExistingCourseViewModel
    {
        //[Required]
        //public Guid CurriculumId { get; set; }

        public byte AcademicYear { get; set; }

        [Required]
        public Guid Course { get; set; }

        [Required]
        public bool IsElective { get; set; } = false;

        public int RequiredCredits { get; set; }
    }
}
