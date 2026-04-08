using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.BudgetBalanceViewModels
{
    public class KardexViewModel
    {
        public string IncomeCurrentAccount { get; set; }
        public string OutcomeCurrentAccount { get; set; }
        public string Month { get; set; }
        public int Year { get; set; }
        public string Logo { get; set; }

        public List<KardexDetailViewModel> Details { get; set; }
    }
}
