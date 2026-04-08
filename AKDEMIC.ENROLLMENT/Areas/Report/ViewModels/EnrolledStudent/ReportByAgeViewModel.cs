using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.EnrolledStudent
{
    public class ReportByAgeViewModel
    {
        public Guid TermId { get; set; }

        public string AgeRanges { get; set; }
    }
}
