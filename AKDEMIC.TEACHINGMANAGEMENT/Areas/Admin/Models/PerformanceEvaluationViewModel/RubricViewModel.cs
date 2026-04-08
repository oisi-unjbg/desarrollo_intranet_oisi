using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.PerformanceEvaluationViewModel
{
    public class RubricViewModel
    {
        public Guid PerformanceEvaluationId { get; set; }
        public Guid? Id { get; set; }
        public string Description { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }
        public string TeacherRaitingDescription { get; set; }
    }
}
