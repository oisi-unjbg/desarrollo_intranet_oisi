using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.CourseRecognitionViewModels
{
    public class EvaluationReportViewModel
    {
        public Guid TermId { get; set; }
        public string Code { get; set; }
        public string Observations { get; set; }
    }
}
