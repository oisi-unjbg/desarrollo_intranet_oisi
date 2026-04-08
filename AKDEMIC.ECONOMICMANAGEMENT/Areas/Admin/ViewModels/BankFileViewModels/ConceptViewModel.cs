using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.BankFileViewModels
{
    public class ConceptViewModel
    {
        public Guid Id { get; set; }

        public string Code { get; set; }
        public string Concept { get; set; }

        public int Transactions { get; set; }

        public decimal TotalAmount { get; set; }

        public bool IsBankTransactionConcept { get; set; }
    }
}
