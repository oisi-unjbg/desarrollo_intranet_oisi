using System;
using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.FormatViewModel
{
    public class LaborViewModel
    {
        public string Cycle { get; set; }
        public int Year { get; set; }
        public String Date { get; set; }
        public List<LaborRow> List { get; set; }
        public string image { get; set; }
        public string Faculty { get; set; }
        public string AcademicDepartment { get; set; }
    }
    public class LaborRow
    {
        public String Time { get; set; }
        public string Teacher { get; set; }
        public string Activity { get; set; }
        public double HT { get; set; }
        public double HP { get; set; }
        public string Topic { get; set; }
        public int Students { get; set; }
    }
}
