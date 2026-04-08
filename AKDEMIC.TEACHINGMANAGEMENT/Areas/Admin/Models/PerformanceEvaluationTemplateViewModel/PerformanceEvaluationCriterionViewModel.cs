using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.PerformanceEvaluationTemplateViewModel
{
    public class PerformanceEvaluationCriterionViewModel
    {
        public Guid? Id { get; set; }
        public Guid TemplateId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
