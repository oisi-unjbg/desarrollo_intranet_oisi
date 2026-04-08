using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.JobViewModels
{
    public class UserScaleViewModel
    {
        public int ExcelRow { get; set; }
        public string Action { get; set; }
        public int State { get; set; }
        public bool IsActive { get; set; }
        public string UserName { get; set; }
        public string Name { get; set; }
        public string PaternalSurName { get; set; }
        public string MaternalSurName { get; set; }
        public string Dni { get; set; }
        public int Sex { get; set; }
        public string Email { get; set; }
        public Guid LaborRegimeId { get; set; }
        public Guid LaborConditionId { get; set; }
        public Guid LaborCategoryId { get; set; }
        public bool IsTeacher { get; set; }
        public Guid? DedicationId { get; set; } = null;
        public Guid? AcademicDepartmentId { get; set; } = null;

    }

    public class UserScaleJobViewModel
    {
        public string UserName { get; set; }
        public Guid? LaborRegimeId { get; set; } = null;
        public Guid? LaborConditionId { get; set; } = null;
        public Guid? LaborCategoryId { get; set; } = null;
        public DateTime? JoinDate { get; set; }
        public DateTime BirthDate { get; set; }
    }
}
