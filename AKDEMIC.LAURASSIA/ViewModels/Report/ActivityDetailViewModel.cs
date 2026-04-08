using System;
using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.ViewModels.Report
{
    public class ActivityDetailViewModel
    {
        public string Deparment { get; set; }
        //public Guid? DeparmentId { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public string Section { get; set; }
        public string Name { get; set; }
        public string Activity { get; set; }
        public string Date { get; set; }
        //public IEnumerable<string> TeachersId { get; set; }
        public string Teachers { get; set; }
        //public DateTime DateBegin { get; set; }
        //public Guid TermId { get; set; }
    }
}
