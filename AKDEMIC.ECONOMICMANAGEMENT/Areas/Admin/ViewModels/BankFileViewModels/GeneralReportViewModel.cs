using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.BankFileViewModels
{
    public class GeneralReportViewModel
    {
        public string DateRange { get; set; }

        public string CurrentAccount { get; set; }

        public int TotalTransactions { get; set; }

        public decimal TotalAmount { get; set; }

        public List<GeneralReportConceptViewModel> Concepts { get; set; }
    }
}
