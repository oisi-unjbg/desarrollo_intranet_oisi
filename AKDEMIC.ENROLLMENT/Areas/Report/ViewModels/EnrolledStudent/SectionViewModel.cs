using System.Collections.Generic;

namespace AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.EnrolledStudent
{
    public class SectionViewModel
    {
        public List<string> Teachers { get; set; }
        public string Term { get; set; }
        public string Faculty { get; set; }
        public string Career { get; set; }
        public string Course { get; set; }
        public string Modality { get; set; }
        public string Section { get; set; }
        public string Semester { get; set; }
        public string Credits { get; set; }
        public string Level { get; set; }
        public int Vacancies { get; set; }
        public int EnrolledStudents { get; set; }
        public int VancaciesAvailable => (Vacancies - EnrolledStudents);
    }
}
