using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Models
{
    public class InstitutionalAlertDetailViewModel
    {
        public Guid Id { get; set; }
        public string Applicant { get; set; }
        public string Dependency { get; set; }
        public string RegisterDate { get; set; }
        public bool Status { get; set; }
        public int Type { get; set; }
        public string Description { get; set; }

        public string Assistant { get; set; }
    }
}
