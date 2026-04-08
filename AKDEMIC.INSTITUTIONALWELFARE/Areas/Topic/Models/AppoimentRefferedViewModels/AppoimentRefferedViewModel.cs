using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Topic.Models.AppoimentRefferedViewModels
{
    public class AppoimentRefferedViewModel
    {
        public Guid AppoimentRefferedId { get; set; }
        public Guid StudentId { get; set; }
        public string UserId { get; set; }
        public string StudentName { get; set; }
        public string NameUserReffered { get; set; }
        public string DateMedicalCare { get; set; }
        public string TimeMedicalCare { get; set; }
        public string DateReffered { get; set; }
        public string Doctor { get; set; }

    }
}
