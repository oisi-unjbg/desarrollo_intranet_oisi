using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CurriculumViewModels
{
    public class CoursesCurriculumViewModel
    {
        public Guid Id { get; set; }
        public string Area { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public int Cycle { get; set; }
        public decimal Credit { get; set; }
        public decimal TotalHours { get; set; }
        public decimal PlannedHours { get; set; }
        public decimal PracticalHours { get; set; }
        public string Regularized { get; set; }
        public int AcademicYearNumber { get; set; }
        public string Requisites { get; set; }
        public string CodRequisites { get; set; }
        public int Category { get; set; }
    }
}