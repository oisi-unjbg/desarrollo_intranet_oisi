using System.Collections.Generic;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.TermViewModels
{
    public class AcademicCalendarViewModel
    {
        public string Logo { get; set; }
        public string SuperiorText { get; set; }
        public string HeaderText { get; set; }
        public string SubheaderText { get; set; }
        public string Term { get; set; }
        public List<AcademicCalendarDateViewModel> Dates { get; set; }
    }
}
