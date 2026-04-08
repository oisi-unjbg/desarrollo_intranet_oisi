using System;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Models.Supply
{
    public class SupplyViewModel
    {
        public Guid Id { get;  set; }
        public string ClassifierCode { get; set; }
        public string ExternalCode { get; set; }
        public string Name { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public string Utility { get; set; }
        public byte CoinType { get; set; }
        public int Year { get; set; }
        public string HighYear { get; set; }
        public string LowYear { get; set; }
        public decimal Discount { get; set; }
        public Guid UnitMeasurementId { get; set; }
        public byte Category { get; set; }
        public string Description { get; set; }
        public Guid SupplyPackageId { get; set; }
    }
}
