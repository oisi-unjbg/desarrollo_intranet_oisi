using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.EnrolledStudent
{
    public class StudentSectionViewModel
    {
        public string UserName { get; set; }

        public string FullName { get; set; }

        public int Year { get; set; }

        public int AcademicYearInt { get; set; }

        public string AcademicYear { get; set; }

        public string Code { get; set; }

        public string Section { get; set; }

        public string Course { get; set; }

        public decimal Credits { get; set; }
    }
}
