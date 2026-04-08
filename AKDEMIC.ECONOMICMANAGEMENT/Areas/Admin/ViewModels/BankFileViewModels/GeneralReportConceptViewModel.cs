using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.BankFileViewModels
{
    public class GeneralReportConceptViewModel
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public int Transactions { get; set; }

        public decimal Amount { get; set; }

        public bool IsTransactionConcept { get; set; }
    }
}
