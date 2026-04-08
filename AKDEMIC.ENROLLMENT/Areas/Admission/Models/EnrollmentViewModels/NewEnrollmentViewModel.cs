using System;
using System.Collections.Generic;

namespace AKDEMIC.ENROLLMENT.Areas.Admission.Models.EnrollmentViewModels
{
    public class NewEnrollmentViewModel
    {
        public Guid CareerId { get; set; }
        public int SortBy { get; set; }
        public List<SectionViewModel> Groups { get; set; }
    }
}
