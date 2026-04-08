using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Overrides;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.SupplierViewModels;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.RequirementViewModel
{
    public class RequirementViewModel
    {
        public Guid Id { get; set; }
        public Guid? OrderId { get; set; }
        public Guid? SupplierId { get; set; }
        public Guid? DependencyId { get; set; }
        public string Type { get; set; }
        public string Supplier { get; set; }
        public string CodeNumber { get; set; }
        public string UserId { get; set; }
        public string Description { get; set; }
        public int Folio { get; set; }
        public string Need { get; set; }
        public string Subject { get; set; }
        public string Code { get; set; }
        public string Status { get; set; }
        public string AcceptanceRejectionReason { get; set; }
        public int StatusInt { get; set; }
        public int SubStatusInt { get; set; }
        public decimal? Cost { get; set; }
        public bool IsInRol { get; set; }
        public bool IsPac { get; set; }
        public bool ForeCast { get; set; }
        public string Comment { get; set; }
        [DataType(DataType.Upload)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.DOCUMENTS)]
        public IEnumerable<IFormFile> DocumentFiles { get; set; }
        public List<Guid?> CatalogItemId { get; set; }
        public List<string> CatalogGoalSecFunctionId { get; set; }
        public List<decimal?> Values { get; set; }
        public List<int?> Quantity { get; set; }
        public decimal? Value { get; set; }
        public int? Quantit { get; set; }
        public List<decimal?> Total { get; set; }
        public List<string> IdComments { get; set; }
        public List<string> CommentItem { get; set; }
        public List<string> Classifier { get; set; }
        public List<string> Activity { get; set; }
        public List<Guid> LstDeleteds { get; set; }
        public string ForeCastString { get; set; }
        public string SubStatusString { get; set; }
        public int StatusOrder { get; set; }

        public RequirementAddCamViewModel RequirementAddCam { get; set; }
        public RequirementSupplierViewModel RequirementSupplier { get; set; }
        public ExecuteObservationViewModel ExecuteObservation { get; set; }
        public RequirementViewModel()
        {
            RequirementAddCam = new RequirementAddCamViewModel();
            RequirementSupplier = new RequirementSupplierViewModel();
            CatalogItemId = new List<Guid?>();
            CatalogGoalSecFunctionId = new List<string>();
            ExecuteObservation = new ExecuteObservationViewModel();
        }


    }


}

