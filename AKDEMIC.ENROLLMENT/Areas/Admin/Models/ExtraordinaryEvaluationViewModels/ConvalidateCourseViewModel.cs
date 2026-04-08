using System;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.ExtraordinaryEvaluationViewModels
{
    public class ConvalidateCourseViewModel
    {
        public Guid StudentId { get; set; }

        public Guid CourseId { get; set; }

        public decimal Grade { get; set; }

        public Guid UserProcedureId { get; set; }
    }
}
