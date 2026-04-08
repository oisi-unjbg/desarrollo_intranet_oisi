using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.CareerDirector.Models.CurriculumViewModels
{
    public class AddExistingCourseViewModel
    {
        [Required]
        public byte AcademicYear { get; set; }

        [Required]
        public Guid CurriculumId { get; set; }

        [Required]
        public Guid Course { get; set; }

        [Required]
        public bool IsElective { get; set; } = false;

        public int RequiredCredits { get; set; }
    }
}
