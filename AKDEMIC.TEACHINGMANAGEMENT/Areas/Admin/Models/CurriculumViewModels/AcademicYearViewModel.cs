using System;
using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CurriculumViewModels
{
    public class AcademicYearViewModel
    {
        public Guid Id { get; set; }
        public int Number { get; set; }

        public List<AcademicYearCourseViewModel> Courses { get; set; }
    }
}
