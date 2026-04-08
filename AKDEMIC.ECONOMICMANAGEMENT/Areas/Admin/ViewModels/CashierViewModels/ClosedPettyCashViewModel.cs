using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.CashierViewModels
{
    public class ClosedPettyCashViewModel
    {
        public Guid Id { get; set; }

        public string Date { get; set; }
        public string UserId { get; set; }
        public string UserFullName { get; set; }
        public string UserName { get; set; }

        public string UpdatedBy { get; set; }

        public decimal InitialAmount { get; set; }

        public decimal AmountCollected { get; set; }

        public decimal TotalAmount => InitialAmount + AmountCollected;

        public decimal DeclaredAmount { get; set; }

        public decimal MissingAmount => (TotalAmount - DeclaredAmount) > 0 ? (TotalAmount - DeclaredAmount) : 0;

        public decimal SurplusAmount => (DeclaredAmount - TotalAmount) > 0 ? (DeclaredAmount - TotalAmount) : 0;
    }
}
