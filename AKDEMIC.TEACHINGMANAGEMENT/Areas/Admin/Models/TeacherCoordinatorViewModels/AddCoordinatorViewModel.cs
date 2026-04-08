using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeacherCoordinatorViewModels
{
    public class AddCoordinatorViewModel
    {
        public Guid CourseId { get; set; }
        public Guid CourseTermId { get; set; }
        public Guid TermId { get; set; }
        public string TeacherId { get; set; }
    }
}
