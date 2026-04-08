using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.SyllabusViewModel
{
    public class AddSyllabusViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Start { get; set; }
        public string End { get; set; }
        public string CourseName { get; set; }
        public Guid CourseTermId { get; set; }
        public Guid TermId { get; set; }
        public Guid SyllabusRequestId { get; set; }
        public string Term { get; set; }

        public byte Type { get; set; }
    }
}
