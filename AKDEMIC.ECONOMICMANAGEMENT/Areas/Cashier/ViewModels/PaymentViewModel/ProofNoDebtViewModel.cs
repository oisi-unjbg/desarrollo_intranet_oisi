using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PaymentViewModel
{
    public class ProofNoDebtViewModel
    {
        public string Image { get; set; }
        public string SubHeader { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
        public int Sex { get; set; }
        public string Date { get; set; }
        public string Location { get; set; }
        public string Career { get; set; }
        public string Faculty { get; set; }
        public string Correlative { get; set; }
        public UniversityInformation University { get; set; }
    }

    public class UniversityInformation
    {
        public string Campus { get; set; }
        public string PhoneNumber { get; set; }
        public string WebSite { get; set; }
        public string Address { get; set; }
        public string Sender { get; set; }
        public string Office { get; set; }
        public string HeaderOffice { get; set; }
    }
}
