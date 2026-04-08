using System;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.Models.CourseViewModels;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.Models.CourseViewModel
{
    public class EvaluationViewModel
    {
        public Guid? EvaluationId { get; set; }

        public string EvaluationName { get; set; }

        public string EvaluationValue { get; set; }

        public EvaluationFieldsViewModel Fields { get; set; }
    }
}
