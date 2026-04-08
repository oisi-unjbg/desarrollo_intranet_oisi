using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels
{
    public class PurchaseOrderViewModel
    {
        public Guid Id { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string Description { get; set; }
        [DataType(DataType.Upload)]
        [Extensions("pdf,docx,doc,dotx,dot", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.FILE_EXTENSIONS)]
        [Display(Name = "Documento para la orden de compra")]
        public IFormFile Document { get; set; }
        public string Title { get; set; }
        public Guid RequirementId { get; set; }


 
    }
}
