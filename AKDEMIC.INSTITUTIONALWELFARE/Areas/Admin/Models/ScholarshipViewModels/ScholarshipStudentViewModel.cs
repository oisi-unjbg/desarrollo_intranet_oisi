using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.ScholarshipViewModels
{
    public class ScholarshipStudentViewModel
    {
        public Guid Id { get; set; }
        public string ApplicationDateFormat { get; set; }
        public byte Status { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public ScholarshipViewModel Scholarship { get; set; }
        public List<RequirementViewModel> Requirements { get; set; }
    }
}
