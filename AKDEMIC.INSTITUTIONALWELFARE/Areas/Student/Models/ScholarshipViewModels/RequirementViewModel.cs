using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Student.Models.ScholarshipViewModels
{
    public class RequirementViewModel
    {
        public Guid? RequirementId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        //Para postulante
        public IFormFile StudentRequirementFile { get; set; }
        public string StudentRequirementFilePath { get; set; }
    }
}
