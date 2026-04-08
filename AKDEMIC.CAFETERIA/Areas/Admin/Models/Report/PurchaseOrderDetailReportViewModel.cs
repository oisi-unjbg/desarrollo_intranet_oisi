using System;
using System.Collections.Generic;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Models.Report
{
    public class PurchaseOrderDetailReportAsPdfViewModel
    {
        public string RUC { get; set; }
        public string ProviderName { get; set; }
        public string CreationDate { get; set; }
        public List<PurchaseOrderDetailReportViewModel> PurchaseOrderDetailReport { get; set; }
    }
    public class PurchaseOrderDetailReportViewModel
    {
        public string supplyOrderGeneratedId { get; set; }
        public string supplyName { get; set; }
        public decimal quantity { get; set; }
        public string ummc { get; set; }
        public string status { get; set; }
        public string totalprice { get; set; }
        public string total { get; set; }
        public string unitprice { get; set; }
        public decimal quantity_solicited { get; set; }
        public int providerSupplyGeneratedId { get; set; }
    }
    public class SupplyOrderDetailReportViewModel
    {
        public int providerSupplyGeneratedId { get; set; }
        public string purchaseId { get; set; }
        public string provider { get; set; }
        public string groupname { get; set; }
        public string supplyName { get; set; }
        public string ummc { get; set; }
        public string totalprice { get; set; }
        public string supplyOrderGeneratedId { get; set; }
        public string quantity_solicited { get; set; }
        /// <summary>
        /// meses m1 :enero
        /// m12: diciembre
        /// </summary>
        public string m1 { get; set; }
        public string m2 { get; set; }
        public string m3 { get; set; }
        public string m4 { get; set; }
        public string m5 { get; set; }
        public string m6 { get; set; }
        public string m7 { get; set; }
        public string m8 { get; set; }
        public string m9 { get; set; }
        public string m10 { get; set; }
        public string m11 { get; set; }
        public string m12 { get; set; }
        public string total { get; set; }
        public string balance { get; set; }
        public string progress { get; set; }
        public Guid PurchaseOrderDetailId { get; set; }
        public Guid PurchaseOrderId { get; set; }
        public Guid ProviderSupplyId { get; set; }
    }
}
