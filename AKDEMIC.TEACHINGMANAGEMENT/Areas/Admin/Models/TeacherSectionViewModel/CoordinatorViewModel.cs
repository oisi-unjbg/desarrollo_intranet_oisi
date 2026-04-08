using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeacherSectionViewModel
{
    public class CoordinatorViewModel
    {
        public Guid CourseId { get; set; }
        public Guid TermId { get; set; }
        public string TeacherCoordinatorId { get; set; }
    }
}
