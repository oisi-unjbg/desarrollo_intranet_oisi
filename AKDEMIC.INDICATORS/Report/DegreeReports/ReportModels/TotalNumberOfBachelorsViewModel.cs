using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AKDEMIC.INDICATORS.Report.DegreeReports.ReportModels
{
    public class TotalNumberOfBachelorsViewModel
    {
        public SelectList CareerSelectList { get; set; }
        public SelectList FacultiesSelectList { get; set; }
        public SelectList ProgramSelectList { get; set; }
    }
    public class TotalNumberOfBachelorsDataViewModel
    {
        public List<Guid> LstPrograms { get; set; }
        public Guid CareerId { get; set; }
    }
}
