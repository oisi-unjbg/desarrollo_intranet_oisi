using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.ViewModels.ConceptIncome
{
    public class DetailedPdfViewModel
    {
        public string Img { get; set; }
        public string CashierUserName { get; set; }
        public List<AKDEMIC.REPOSITORY.Repositories.EconomicManagement.Templates.Payment.PaymentsDetailedTemplate> Payments { get; set; }
        public string DateRange { get; set; }
    }
}
