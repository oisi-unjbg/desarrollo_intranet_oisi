namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.BudgetBalanceViewModels
{
    public class BudgetDetailViewModel
    {
        public string Dependency { get; set; }

        public decimal PrevBalance { get; set; }

        public decimal Canceled { get; set; }
        public decimal Income { get; set; }
        public decimal Expense { get; set; }
        public decimal FinancialExpense { get; set; }

        public decimal Transfer { get; set; }
        public decimal Devolution { get; set; }

        public decimal Provision { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal AvailableAmount { get; set; }
    }
}
