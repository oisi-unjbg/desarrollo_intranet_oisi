using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CourseComponentViewModel
{
    public class EditCourseComponentViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int QuantityOfUnits { get; set; }
    }
}