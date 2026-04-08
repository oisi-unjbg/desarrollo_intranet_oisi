using System.Collections.Generic;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserExternalProcedureDependencyReportViewModels
{
    public class UserExternalProcedureDependencyReportViewModel
    {
        public DependencyViewModel DependencyViewModel { get; set; }

        public Dictionary<string, string> PaymentStatusValues { get; set; }
        public Dictionary<string, string> UserExternalProcedureStatusValues { get; set; }
    }
}
