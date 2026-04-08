using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.BudgetBalanceViewModels
{
    public class BudgetReportViewModel
    {
        public string IncomeCurrentAccount { get; set; }
        public string OutcomeCurrentAccount { get; set; }
        public string Date { get; set; }
        public string Logo { get; set; }
        public List<BudgetDetailViewModel> Details { get; set; }

        public decimal PrevBalance { get; set; }

        public decimal TotalIncome { get; set; }
        public decimal TotalDevolution { get; set; }

        public decimal TotalCanceled { get; set; }
        public decimal TotalExpense { get; set; }

        public decimal TotalTransfer { get; set; }

        public decimal TotalProvision { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal TotalAvailableAmount { get; set; }
    }
}
