using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.SectionGroupViewModels
{
    public class StudentSectionViewModel
    {
        public Guid StudentSectionId { get; set; }
        public Guid? SectionGroupId { get; set; }

        public string UserName { get; set; }
        public string FullName { get; set; }
    }
}
