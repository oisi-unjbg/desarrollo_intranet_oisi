using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.EnrolledStudent
{
    public class DetailedReportPdfViewModel
    { 
        public string Term { get; set; }
        public string Code { get; set; }
        public string Career { get; set; }
        public string Logo { get; set; }
        public string SuperiorText { get; set; }
        public string HeaderText { get; set; }
        public string SubheaderText { get; set; }

        public List<StudentViewModel> Students { get; set; }
        public List<StudentSectionViewModel> StudentSections { get; set; }
    }
}
