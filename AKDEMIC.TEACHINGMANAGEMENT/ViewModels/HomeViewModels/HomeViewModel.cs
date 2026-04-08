using AKDEMIC.ENTITIES.Models.Generals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.ViewModels.HomeViewModels
{
    public class HomeViewModel
    {
        public UserAnnouncement UserAnnouncement{ get; set; }
        public List<BeginningAnnouncement> BeginningAnnouncements { get; set; }
        public List<TeacherSyllabusViewModel> TeacherSyllabus { get; set; }
        public int TeacherCourseQuantity { get; set; }
    }

    public class TeacherSyllabusViewModel
    {
        public string Course { get; set; }
        public string Code { get; set; }
        public string Curriculum { get; set; }
    }
}
