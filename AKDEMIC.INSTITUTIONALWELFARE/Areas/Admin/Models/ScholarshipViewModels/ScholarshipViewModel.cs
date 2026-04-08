using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.ScholarshipViewModels
{
    public class ScholarshipViewModel
    {
        public Guid? Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ApplicationStartDate { get; set; }
        public string ApplicationEndDate { get; set; }
        public Guid ScholarshipTypeId { get; set; }
        public List<RequirementViewModel> Requirements { get; set; }
        public List<FormatViewModel> Formats { get; set; }
    }
}
