using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Student.Models.ScholarshipViewModels
{
    public class ScholarshipViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ApplicationStartDateFormat { get; set; }
        public string ApplicationEndDateFormat { get; set; }
        public DateTime ApplicationStartDate { get; set; }
        public DateTime ApplicationEndDate { get; set; }
        public string ScholarshipType { get; set; }
        public ScholarshipStudentViewModel Student { get; set; }
        public List<RequirementViewModel> Requirements { get; set; }
        public List<FormatViewModel> Formats { get; set; }
    }
}
