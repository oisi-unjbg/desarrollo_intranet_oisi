using System;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.CourseRecognitionViewModels
{
    public class PreviousCourseViewModel
    {
        public Guid Id { get; set; }
        public string CourseName{ get; set; }
        public string TermName { get; set; }
        public string CareerName { get; set; }
        public int Grade { get; set; }
         
    }
}
