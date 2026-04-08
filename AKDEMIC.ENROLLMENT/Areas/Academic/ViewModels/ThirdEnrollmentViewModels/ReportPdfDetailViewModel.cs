using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Academic.ViewModels.ThirdEnrollmentViewModels
{
    public class ReportPdfDetailViewModel
    {
        public string Code { get; set; }

        public string FullName { get; set; }

        public string Career { get; set; }

        public string Course { get; set; }

        public int AcademicYear { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }
    }
}
