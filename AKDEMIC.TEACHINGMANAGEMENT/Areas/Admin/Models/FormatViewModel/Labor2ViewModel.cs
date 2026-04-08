using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.FormatViewModel
{
    public class Labor2ViewModel
    {
        public string Cycle { get; set; }
        public int Year { get; set; }
        public string Date { get; set; }
        public List<Labor2Row> List { get; set; }
        public string image { get; set; }
        public string Faculty { get; set; }
        public string AcademicDepartment { get; set; }
    }
    public class Labor2Row
    {
        public string Time { get; set; }
        public string Teacher { get; set; }
        public string Course { get; set; }
        public string Activity { get; set; }
        public string Type { get; set; }
        public string Cycle { get; set; }
        public string Classroom { get; set; }
        public string Section { get; set; }
        public string Topic { get; set; }
    }
}
