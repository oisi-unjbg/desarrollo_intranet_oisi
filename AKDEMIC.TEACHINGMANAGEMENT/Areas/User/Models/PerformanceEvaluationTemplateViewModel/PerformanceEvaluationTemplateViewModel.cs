using System;
using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.User.Models.PerformanceEvaluationTemplateViewModel
{
    public class PerformanceEvaluationTemplateViewModel
    {
        public Guid? Id { get; set; }
        public byte Max { get; set; }
        public Guid TemplateId { get; set; }
        public string FromRoleId { get; set; }
        public string FromId { get; set; }
        public string Target { get; set; }
        public string Instructions { get; set; }
        public PerformanceEvaluationToUserViewModel ToUser { get; set; }
        public List<PerformanceEvaluationCriterionViewModel> Criterions { get; set; }
        public List<PerformanceEvaluationQuestionViewModel> Questions { get; set; }
    }

    public class PerformanceEvaluationQuestionViewModel
    {
        public DateTime? CreatedAt { get; set; }
        public Guid? Id { get; set; }
        public Guid? CriterionId { get; set; }
        public Guid QuestionId { get; set; }
        public string Description { get; set; }
        public byte Value { get; set; }
    }

    public class PerformanceEvaluationToUserViewModel
    {
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string AcademicDepartment { get; set; }
        public string Sex { get; set; }
    }

    public class PerformanceEvaluationCriterionViewModel
    {
        public DateTime? CreatedAt { get; set; }
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
}
