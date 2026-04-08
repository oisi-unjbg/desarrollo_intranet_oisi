using System;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CourseViewModels;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CourseViewModel
{
    public class SylabusViewModel
    {
        public Guid Id { get; set; }

        public Guid CourseId { get; set; }

        public string CourseCode { get; set; }

        public string CourseName { get; set; }

        public string TermName { get; set; }
        public bool HasGrades { get; set; }

        public Guid TermId { get; set; }

        public UnitViewModel Unit { get; set; }

        public UnitActivityViewModel UnitActivity { get; set; }

        public EvaluationViewModel Evaluation { get; set; }

        public UnitResourceViewModel UnitResource { get; set; }

        public CourseEditViewModel CourseEditViewModel { get; set; }
    }
}
