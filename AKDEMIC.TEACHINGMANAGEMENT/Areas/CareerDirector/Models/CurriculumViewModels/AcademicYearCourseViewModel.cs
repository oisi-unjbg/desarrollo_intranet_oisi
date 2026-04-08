using System;
using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.CareerDirector.Models.CurriculumViewModels
{
    public class AcademicYearCourseViewModel
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        public string Course { get; set; }
        public bool IsElective { get; set; }
        public List<PreRequisiteViewModel> PreRequisites { get; set; }
    }
}
