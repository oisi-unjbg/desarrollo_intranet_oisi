using AKDEMIC.ENTITIES.Models.EconomicManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.BankFileViewModels
{
    public class LoadBatchViewModel
    {
        public List<DateTime> ProcessedDates { get; set; }
        public List<BankTemporalPayment> ValidPayments { get; set; }
        public List<BankTemporalPayment> InvalidPayments { get; set; }
        public bool InvalidExcelFormat { get; set; }
    }
}
