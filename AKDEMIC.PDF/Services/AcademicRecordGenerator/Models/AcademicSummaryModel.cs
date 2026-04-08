using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.PDF.Services.AcademicRecordGenerator.Models
{
    public class AcademicSummaryModel
    {
        public decimal TotalCredits { get; set; }
        public decimal ApprovedCredits { get; set; }
        public int StudentAcademicYear { get; set; }
        public int? MeritOrder { get; set; }
        public string Order { get; set; }
        public decimal WeightedAverageGrade { get; set; }
        public decimal WeightedAverageCumulative { get; set; }
        public string Observations { get; set; }
        public string Condition { get; set; }
        public string Status { get; set; }
    }
}
