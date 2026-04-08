using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.TUTORING.Areas.Admin.ViewModels.TutoringPlanViewModels
{
    public class PlanViewModel
    {
        public bool ResultPlan { get; set; }
        public bool ResultCareer { get; set; }

    }

    public class TutorPlanViewModel
    {
        [Required]
        public Guid CareerId { get; set; }
        public IFormFile PlanFile { get; set; }
    }
}
