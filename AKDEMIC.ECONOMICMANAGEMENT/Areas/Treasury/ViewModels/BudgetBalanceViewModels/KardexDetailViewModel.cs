namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.BudgetBalanceViewModels
{
    public class KardexDetailViewModel
    {
        public string Date { get; set; }
        public string Siaf { get; set; }
        public string Invoice { get; set; }
        public string Document { get; set; }
        public string Order { get; set; }
        public string Concept { get; set; }
        public string Month { get; set; }
        public string Unit { get; set; }
        public string Comment { get; set; }

        public decimal Transfer { get; set; }
        public decimal Provision { get; set; }
        public decimal Income { get; set; }
        public decimal Expense { get; set; }

        public decimal TotalAmount { get; set; }
        public decimal AvailableAmount { get; set; }
    }
}
