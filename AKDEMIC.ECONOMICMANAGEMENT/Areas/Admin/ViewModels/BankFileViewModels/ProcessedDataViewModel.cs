using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.BankFileViewModels
{
    public class ProcessedDataViewModel
    {
        public string StartDate { get; set; }

        public string EndDate { get; set; }
        
        public string StartDateString { get; set; }

        public string EndDateString { get; set; }

        public DateTime StartDateDatetime { get; set; }

        public DateTime EndDateDateTime { get; set; }

        public int TotalTransactions { get; set; }

        public decimal TotalAmount { get; set; }

        public Guid EntityFormatId { get; set; }

        public List<ConceptViewModel> Concepts { get; set; }
    }
}
