namespace AKDEMIC.ECONOMICMANAGEMENT.ViewModels.TemplateViewModels
{
    public class InvoiceDetailViewModel
    {
        public decimal Quantity { get; set; }
        public decimal UnitaryAmount { get; set; }
        public string Concept { get; set; }
        public decimal Amount { get; set; }
        public string Code { get; set; }
        //public string Classifier { get; set; }
        public bool IsTaxed { get; set; }
        public decimal Exonerated { get; set; }
    }
}
