using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.CourseRecognitionViewModels
{
    public class UpdateEvaluationReportViewModel
    {
        public Guid AcademicHistoryId { get; set; }
        public Guid EvaluationReportId { get; set; }
        public string EvaluationReportCode { get; set; }
        public string Observation { get; set; }
        public IFormFile File { get; set; }
        public Guid TermId { get; set; }
    }
}
