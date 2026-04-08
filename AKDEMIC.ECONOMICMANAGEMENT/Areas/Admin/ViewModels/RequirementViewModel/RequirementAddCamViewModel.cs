using System;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.RequirementViewModel
{
    public class RequirementAddCamViewModel
    {
        public Guid Id { get; set; }
        public Guid Urqid { get; set; }
        public string ProcessType { get; set; }
        public string ProcessNomenclature { get; set; }
        public string PurposeHiring { get; set; }
        public string AmountReferenceValue { get; set; }
        public string Relation { get; set; }
        public string References { get; set; }
    }
}
