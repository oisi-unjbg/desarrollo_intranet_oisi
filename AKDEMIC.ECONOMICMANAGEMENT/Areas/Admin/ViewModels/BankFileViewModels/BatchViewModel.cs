using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.BankFileViewModels
{
    public class BatchViewModel
    {
        public List<string> Test { get; set; }

        public List<ProcessPaymentViewModel> Documents { get; set; }
    }
}