using System;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.SupplierViewModels
{
    public class RequirementSupplierViewModel
    {
        public Guid Id { get; set; }
        public Guid RequirementId { get; set; }
        public Guid PhaseId { get; set; }
        public Guid SupplierId { get; set; }
        public string Summoned { get; set; }
        public string SummonedDate { get; set; }
        public string Awarded { get; set; }
        public string AwardedDate { get; set; }
        public byte? RatioAwarded { get; set; }
        public string RatioAwardedString { get; set; }
        public string DescriptionAwarded { get; set; }
        public string GrantingGoodPro { get; set; }
        public string GrantingGoodProDate { get; set; }
        public string Spoiled { get; set; }
        public string SpoiledDate { get; set; }
        public string DescriptionSpoiled { get; set; }
        public string ContractNumber { get; set; }
        public string ServiceOrPurchaseOrder { get; set; }
        public string ServiceOrPurchaseOrderNumber { get; set; }
        public int? AmountAwarded { get; set; }
        public string StartDateExecution { get; set; }
        public string TermDateExecution { get; set; }
        public string EndDateExecution { get; set; }
        public string EndDateExecutionSet { get; set; }
    }
}
