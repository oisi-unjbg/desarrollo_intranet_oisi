using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CurriculumViewModels
{
    public class CurriculumReport
    {
        public string TechnologyOffice { get; set; }
        public int[] Cicles { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }
        public List<CoursesCurriculumViewModel> CurriculumList { get; set; }
        public string Logo { get; set; }
        public string Faculty { get; set; }
        public string Career { get; set; }
    }
}
