using System;
using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.SectionGroupViewModels
{
    public class SectionViewModel
    {
        public Guid SectionId { get; set; }
        public string Section { get; set; }
        public string Course { get; set; }
        public List<GroupViewModel> Groups { get; set; }
    }

    public class GroupViewModel
    {
        public string Teacher { get; set; }
        public Guid SectionGroupId { get; set; }
        public string GroupCode { get; set; }
    }
}
