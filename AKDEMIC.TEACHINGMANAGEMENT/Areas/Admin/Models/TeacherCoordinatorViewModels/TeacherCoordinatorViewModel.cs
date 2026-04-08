using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeacherCoordinatorViewModels
{
    public class TeacherCoordinatorViewModel
    {
        public Guid CourseId { get; set; }
        public Guid CourseTermId { get; set; }
        public string Course { get; set; }
        public string Coordinator { get; set; }

    }
}
