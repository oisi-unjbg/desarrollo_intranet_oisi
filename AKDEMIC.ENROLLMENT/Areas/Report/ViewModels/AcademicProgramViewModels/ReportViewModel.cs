using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.AcademicProgramViewModels
{
    public class ReportViewModel
    {
        public string Term { get; set; }
        public string Logo { get; set; }
        public string SuperiorText { get; set; }
        public string HeaderText { get; set; }
        public string SubheaderText { get; set; }

        public List<CurriculumViewModel> Curriculums { get; set; }
    }
}
