using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.AcademicDepartmentViewModels
{
    public class AcademicDepartmentViewModel
    {
        public Guid AcademicDepartmentId { get; set; }
        public string DirectorId { get; set; }
        public string SecretaryId { get; set; }
        public string CoordinatorId { get; set; }
    }
}
