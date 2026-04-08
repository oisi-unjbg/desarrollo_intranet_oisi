using System;
using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.SurveyManagementViewModels
{
    public class Meta
    {
        public int Page { get; set; }
        public int Pages { get; set; }
        public int PerPage { get; set; }
        public int Total { get; set; }
        public string Field { get; set; }
        public IEnumerable<Guid> RowIds { get; set; }
        public bool SelectedAllRows { get; set; }
    }
}
