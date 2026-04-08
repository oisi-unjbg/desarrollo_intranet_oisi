using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentTurnViewModels
{
    public class IndexViewModel
    {
        public Guid EnrollmentShiftId { get; set; }

        public string Term { get; set; }

        public CareerShiftViewModel Fields { get; set; }
    }
}
