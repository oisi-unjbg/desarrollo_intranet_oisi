using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.ViewModels.JobViewModels
{
    public class ExamDetailViewModel
    {
        public Guid Id { get; set; }
        public Guid ExamResolutionId { get; set; }
        public decimal Num { get; set; }
        public bool IsCorrect { get; set; }
    }

    public class CurriculumCareerViewModel
    {
        public Guid CurriculumId { get; set; }
        public string CurriculumCode { get; set; }
        public string CareerCode { get; set; }
    }
}
