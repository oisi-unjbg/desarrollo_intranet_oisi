using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CurriculumViewModels
{
    public class CurriculumStudentReport
    {
        public int[] Cicles { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }
        public string Logo { get; set; }
        public string Faculty { get; set; }
        public List<CurriculumStudentReportRow> CurriculumList { get; set; }
    }

    public class CurriculumStudentReportRow
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Speciality { get; set; }
        public int Cycle { get; set; }
        public decimal RequeridCredit { get; set; }
        public decimal Credit { get; set; }
        public decimal TotalHours { get; set; }
        public string Requirement { get; set; }

        public decimal PlannedHours { get; set; } //TheoricalHours
        public decimal PracticalHours { get; set; }
        public decimal SeminarHours { get; set; }
        public decimal VirtualHours { get; set; }
    }
}
