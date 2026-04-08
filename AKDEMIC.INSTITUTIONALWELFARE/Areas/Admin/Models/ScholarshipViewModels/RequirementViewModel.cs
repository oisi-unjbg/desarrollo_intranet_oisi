using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.ScholarshipViewModels
{
    public class RequirementViewModel
    {
        public Guid? Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int ToDo { get; set; }

        //
        public string StudentRequirementFilePath { get; set; }
    }
}
