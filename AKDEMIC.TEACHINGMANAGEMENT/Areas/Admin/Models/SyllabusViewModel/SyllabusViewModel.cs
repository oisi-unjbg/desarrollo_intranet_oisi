using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.SyllabusViewModel
{
    public class SyllabusViewModel
    {  
        public String Name { get; set; }

        public String Start { get; set; }

        public String End { get; set; }

        public String CourseName { get; set; }

        public Guid CourseTermId { get; set; } 

        public Guid SyllabusRequestId { get; set; }

        public string Term { get; set; }

    }
}
