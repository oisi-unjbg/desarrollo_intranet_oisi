using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.RequirementViewModel
{
    public class OrderViewModel
    {
        public Guid Id { get; set; }
        public Guid UserRequirementId { get; set; }
        public int Number { get; set; }
        public string EndDate { get; set; }
        public string StartDate { get; set; }
        public decimal Cost { get; set; }
        public string Description { get; set; }
        [DataType(DataType.Upload)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.DOCUMENTS)]
        public IFormFile DocumentFile { get; set; }
        public int Status { get; set; } = 1;
        public string Title { get; set; }
        public bool IsDelivered { get; set; }
        public bool Type { get; set; }
        public bool TypeRe { get; set; }
        public int FundingSource { get; set; }
        public string ProcessType { get; set; }
        public string ProcessNomenclature { get; set; }
        public string PurposeHiring { get; set; }
        public string AmountReferenceValue { get; set; }
        public string TypeOrder { get; set; }
    }
}
