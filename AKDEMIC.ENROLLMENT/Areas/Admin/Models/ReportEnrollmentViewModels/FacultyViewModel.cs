using System.Collections.Generic;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.ReportEnrollmentViewModels
{
    public class FacultyViewModel
    {
        public string Faculty { get; set; }
        public string FacultyCode { get; set; }
        public int Total { get; set; }
        public List<CareerViewModel> CareersViewModel { get; set; }
    }
    public class CareerViewModel
    {
        public string Career { get; set; }
        public int Total{ get; set; }
    }
}
