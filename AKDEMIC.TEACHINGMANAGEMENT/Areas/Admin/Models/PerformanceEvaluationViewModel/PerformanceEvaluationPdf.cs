using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.PerformanceEvaluationViewModel
{
    public class PerformanceEvaluationPdf
    {
        public string Term { get; set; }
        public string AcademicDepartment { get; set; }
        public string Header { get; set; }
        public string SubHeader { get; set; }
        public string Image { get; set; }
        public int Top { get; set; }
        public List<PerformanceEvaluationUserPdf> Users  { get; set; }
    }

    public class PerformanceEvaluationUserPdf
    {
        public int Number { get; set; }
        public string UserCode { get; set; }
        public string UserFullName { get; set; }
        public decimal StudentFinalGrade { get; set; }
        public decimal AuthorityFinalGrade { get; set; }
        public decimal FinalGrade { get; set; }
        public decimal Qualification{ get; set; }
        public string Assessment { get; set; }
    }
}
