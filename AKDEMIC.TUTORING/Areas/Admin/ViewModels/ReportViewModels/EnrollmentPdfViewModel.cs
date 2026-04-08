using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TUTORING.Areas.Admin.ViewModels.ReportViewModels
{
    public class EnrollmentPdfViewModel
    {
        public string Image { get; set; }
        public string Faculty { get; set; }
        public string AcademicProgram { get; set; }
        public string Career { get; set; }
        public string Term { get; set; }
        public string AcademicYear { get; set; }
        public List<EnrollmentPdFDetailViewModel> Students { get; set; }
    }

    public class EnrollmentPdFDetailViewModel
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Modality { get; set; }
        public string Document { get; set; }
        public string Career { get; set; }
        public string AcademicYear { get; set; }
    }
}
