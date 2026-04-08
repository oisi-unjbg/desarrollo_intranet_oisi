using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Student.Models.ScholarshipViewModels
{
    public class ScholarshipStudentViewModel
    {
        public Guid? Id { get; set; }
        public string Status { get; set; }
        public string ApplicationDateTime { get; set; }
        public List<RequirementViewModel> Requirements { get; set; }
    }
}
