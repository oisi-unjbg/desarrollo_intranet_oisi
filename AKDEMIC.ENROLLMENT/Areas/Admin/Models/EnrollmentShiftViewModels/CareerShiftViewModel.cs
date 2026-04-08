using System;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentShiftViewModels
{
    public class CareerShiftViewModel
    {
        public Guid CareerId { get; set; }

        public string StartDateTime { get; set; }

        public string EndDateTime { get; set; }
    }
}
