using System.Collections.Generic;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserProcedureReportViewModels
{
    public class UserProcedureReportViewModel
    {
        public ProcedureViewModel ProcedureViewModel { get; set; }

        public Dictionary<string, string> PaymentStatusValues { get; set; }
        public Dictionary<string, string> UserProcedureStatusValues { get; set; }
    }
}
