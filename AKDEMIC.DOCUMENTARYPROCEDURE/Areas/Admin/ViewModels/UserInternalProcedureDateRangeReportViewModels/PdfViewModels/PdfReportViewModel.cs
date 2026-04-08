using System.Collections.Generic;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserInternalProcedureDateRangeReportViewModels.PdfViewModels
{
    public class PdfReportViewModel
    {
        public string Image { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public List<UserExternalProcedureRecordViewModel> UserExternalProcedureRecords { get; set; }
    }

    public class UserExternalProcedureRecordViewModel
    {
        public int GeneratedId { get; set; }
        public string DateReceived { get; set; }
        public string Document { get; set; }
        public string Sender { get; set; }
        public int Fol { get; set; }
        public string Matter { get; set; }
        public string DerivedTo { get; set; }
        public string ReceivedDate { get; set; }
    }
}
