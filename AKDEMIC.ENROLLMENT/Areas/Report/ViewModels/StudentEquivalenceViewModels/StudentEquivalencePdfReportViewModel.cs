using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.StudentEquivalenceViewModels
{
    public class StudentEquivalencePdfReportViewModel
    {
        public string Faculty { get; set; }
        public string Logo { get; set; }

        public string Career { get; set; }

        public string Term { get; set; }

        public List<StudentEquivalenceViewModel> Students { get; set; }
    }

    public class StudentEquivalenceViewModel
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public string Career { get; set; }

        public string Faculty { get; set; }

        public int AcademicYear { get; set; }
    }
}
