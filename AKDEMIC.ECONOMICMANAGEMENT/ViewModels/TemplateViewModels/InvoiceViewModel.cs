using System;
using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.ViewModels.TemplateViewModels
{
    public class InvoiceViewModel
    {
        public int FontSize { get; set; }
        public string Title { get; set; } = "";
        public string DocumentType { get; set; } = "";

        public string UserFullName { get; set; } = "";
        public string User { get; set; } = "";
        public string Career { get; set; }

        public string Number { get; set; } = "";

        public string Date { get; set; } = "";
        public string Time { get; set; } = "";
        public DateTime DateTime { get; set; }

        public string FullName { get; set; } = "";
        public string Username { get; set; }

        public string Ruc { get; set; } = "";

        public string Address { get; set; } = "";
        public string Dependency { get; set; } = "";

        public decimal TotalAmount { get; set; } = 0.00M;

        public decimal Discount { get; set; } = 0.00M;

        public decimal SubTotal { get; set; } = 0.00M;

        public decimal Igv { get; set; } = 0.00M;

        public string AmountAsWords { get; set; } = "";

        public List<InvoiceDetailViewModel> Details { get; set; }

        //public string Company { get; set; }

        public string InstitutionName { get; set; }

        public string InstitutionRuc { get; set; }
        public string InstitutionAddress { get; set; }

        public string UserGenerate { get; set; }

        public string Comment { get; set; }

        public bool IsAnulled { get; set; }
    }
}
