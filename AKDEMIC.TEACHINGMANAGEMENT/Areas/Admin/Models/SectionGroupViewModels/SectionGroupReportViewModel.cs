using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.SectionGroupViewModels
{
    public class SectionGroupReportViewModel
    {
        public string Img { get; set; }
        public string Course { get; set; }
        public string Section { get; set; }
        public string SectionGroup { get; set; }
        public List<StudentSectionViewModel> Students { get; set; }
    }
}
