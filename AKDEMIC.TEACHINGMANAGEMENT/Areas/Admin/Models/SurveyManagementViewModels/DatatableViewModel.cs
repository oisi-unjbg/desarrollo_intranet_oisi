using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.SurveyManagementViewModels
{
    public class DatatableViewModel
    {

        public Meta Meta { get; set; }
        public IEnumerable<SectionViewModel> Data { get; set; }
    }
}
