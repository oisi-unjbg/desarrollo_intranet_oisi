using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Models
{
    public class InstitutionalAlertViewModel
    {
        public Guid Id { get; set; }
        public string Applicant { get; set; }
        public string Register { get; set; }
        public string Dependency { get; set; }
        public DateTime RegisterDateTime { get; set; }
        public string Status { get; set; }
    }
}
