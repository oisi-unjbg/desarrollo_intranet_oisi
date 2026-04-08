using System;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PettyCashViewModels
{
    public class ClosedPettyCashViewModel
    {
        public Guid Id { get; set; }

        public string Date { get; set; }

        public decimal InitialAmount { get; set; }

        public decimal AmountCollected { get; set; }

        public decimal TotalAmount => InitialAmount + AmountCollected;

        public decimal DeclaredAmount { get; set; }

        public decimal MissingAmount => (TotalAmount - DeclaredAmount) > 0 ? (TotalAmount - DeclaredAmount) : 0;

        public decimal SurplusAmount => (DeclaredAmount - TotalAmount) > 0 ? (DeclaredAmount - TotalAmount) : 0;
    }
}
