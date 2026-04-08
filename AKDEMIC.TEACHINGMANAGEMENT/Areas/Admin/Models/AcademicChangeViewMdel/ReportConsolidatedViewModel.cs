using AKDEMIC.REPOSITORY.Repositories.Enrollment.Templates.TeacherSection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.AcademicChangeViewMdel
{
    public class ReportConsolidatedViewModel
    {
        public string HeaderText { get; set; }
        public string AcademicDepartment { get; set; }
        public string Image { get; set; }
        public List<ConsolidatedAcademicLoadReport> Consolidated { get; set; }
    }
}
