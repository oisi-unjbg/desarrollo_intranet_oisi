using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Academic.ViewModels.SanctionedStudentViewModels
{
    public class ReportPdfDetailViewModel
    {
        public string Code { get; set; }

        public string FullName { get; set; }

        public string Career { get; set; }

        public string Faculty { get; set; }

        public int AcademicYear { get; set; }

        public string LastTerm { get; set; }
    }
}
