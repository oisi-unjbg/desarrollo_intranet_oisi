using System.Collections.Generic;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserInternalProcedureDependencyReportViewModels
{
    public class UserInternalProcedureDependencyReportViewModel
    {
        public DependencyViewModel DependencyViewModel { get; set; }

        public Dictionary<string, string> InternalProcedurePriorityValues { get; set; }
        public Dictionary<string, string> UserInternalProcedureStatusValues { get; set; }
    }
}
