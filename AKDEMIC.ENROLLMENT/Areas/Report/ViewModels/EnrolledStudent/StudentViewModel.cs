using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.EnrolledStudent
{
    public class StudentViewModel
    {
        public string UserName { get; set; }

        public string FullName { get; set; }

        public int Year { get; set; }

        public string AcademicYear { get; set; }

        public List<StudentSectionViewModel> Sections { get; set; }
    }
}
