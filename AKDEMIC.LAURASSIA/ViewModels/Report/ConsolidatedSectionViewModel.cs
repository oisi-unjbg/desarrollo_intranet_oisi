using System;
using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.ViewModels.Report
{
    public class ConsolidatedSectionViewModel
    {
        public string Deparment { get; set; }
        public Guid DeparmentId { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public string Section { get; set; }
        public int Forums { get; set; }
        public int Exams { get; set; }
        public int Conferences { get; set; }
        public int Units { get; set; }
        public int Homeworks { get; set; }
        public int Readings { get; set; }
        public int Classes { get; set; }
        public List<string> TeachersId { get; set; }
        public List<string> Teachers { get; set; }
        public string Term { get; set; }
        public Guid TermId { get; set; }
        public Guid SectionId { get; set; }
        public int Students { get; set; }
        public string Number { get; set; }
    }
}
