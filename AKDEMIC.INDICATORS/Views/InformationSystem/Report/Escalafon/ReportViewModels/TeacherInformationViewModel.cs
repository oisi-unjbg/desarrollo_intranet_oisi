using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INDICATORS.Views.InformationSystem.Report.Escalafon.ReportViewModels
{
    public class TeacherInformationViewModel
    {
        public string AcademicDepartment { get; set; }
        public Guid? AcademicDepartmentId { get; set; } = null;

        public string Dedication { get; set; }
        public Guid? TeacherDedicationId { get; set; } = null;

        public string Condition { get; set; }
        public Guid? WorkerLaborConditionId { get; set; } = null;

        public string Category { get; set; }
        public Guid? WorkerLaborCategoryId { get; set; } = null;

        public int Total { get; set; }
    }
}
