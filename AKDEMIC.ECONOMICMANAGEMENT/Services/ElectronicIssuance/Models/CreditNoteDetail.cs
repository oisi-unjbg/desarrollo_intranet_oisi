namespace AKDEMIC.ECONOMICMANAGEMENT.Services.ElectronicIssuance.Models
{
    public class CreditNoteDetail
    {
        public string Name { get; set; }

        public string InternalCode { get; set; }

        public decimal UnitaryPrice { get; set; }

        public string UnitOfMeasure { get; set; }

        public decimal Quantity { get; set; }

        public decimal DiscountPercentage { get; set; }
    }
}