using System.Collections.Generic;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Academic.ViewModels.StudentInformation
{
    public class MeritChartViewModel
    {
        public string StudentName { get; set; }
        public string Career { get; set; }
        public string AcademicProgram { get; set; }
        public string StudentCode { get; set; }
        public decimal WeightedAverage { get; set; }
        public IEnumerable<MeritChartDetailViewModel> Details { get; set; }
        public bool IsGraduated { get; set; }
        public int StudentGender { get; set; }
        public string CurrentSemester { get; set; }
        public string PageCode { get; set; }
        public string Date { get;  set; }
        public string Location { get;  set; }
        public string ImageQR { get; set; }
    }

    public class MeritChartDetailViewModel
    {
        public string Term { get; set; }
        public int MeritOrder { get; set; }
        public decimal Average { get; set; }
        public int ApprovedCredits { get; set; }
        public int TotalStudents { get; set; }
        public string Observations { get; set; }
    }
}
