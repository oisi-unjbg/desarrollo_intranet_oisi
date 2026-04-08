using System.Collections.Generic;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserProcedureDependencyReportViewModels
{
    public class UserProcedureDependencyReportViewModel
    {
        public DependencyViewModel DependencyViewModel { get; set; }

        public Dictionary<string, string> PaymentStatusValues { get; set; }
        public Dictionary<string, string> UserProcedureStatusValues { get; set; }
    }
}
