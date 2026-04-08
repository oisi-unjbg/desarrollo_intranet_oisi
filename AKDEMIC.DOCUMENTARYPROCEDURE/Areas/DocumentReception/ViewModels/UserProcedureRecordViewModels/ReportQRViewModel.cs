using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.ViewModels.UserProcedureRecordViewModels
{
    public class ReportQRViewModel
    {
        public string QRCode { get; set; }
        public string Number { get; set; }
        public string FullName { get; set; }
        public string Document { get; set; }
        public string Date { get; set; }
    }
}
