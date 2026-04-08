using System.Collections.Generic;

namespace AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.EnrolledStudent
{
    public class SectionEnrolledReportPDFViewModel
    {
        public SectionViewModel SectionDetail { get; set; }
        public string Logo { get; set; }
        public string SuperiorText { get; set; }
        public string HeaderText { get; set; }
        public string SubheaderText { get; set; }
        public int Type { get; set; }

        public List<EnrolledStudentViewModel> EnrolledStudents { get; set; }

    }

    public class EnrolledStudentViewModel
    {
        public string UserName { get; set; }
        public string FullName { get; set; }
        public int Try { get; set; }
        public string Modality { get; set; }
    }


}
