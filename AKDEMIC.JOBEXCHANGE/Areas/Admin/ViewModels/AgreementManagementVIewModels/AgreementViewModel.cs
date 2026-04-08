using AKDEMIC.JOBEXCHANGE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.AgreementManagementVIewModels
{
    public class AgreementViewModel
    {
        public Guid Id { get; set; }
        public int Year { get; set; }
        public string Institution { get; set; }
        public string Type { get; set; }
        public string Modality { get; set; }
        public string Name { get; set; }
        public string Objective { get; set; }
        public string Resolution { get; set; }
        public string Coordinator { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public bool IsUndefined { get; set; }
        [DataType(DataType.Upload)]
        [Extensions("pdf,docx,doc", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.FILE_EXTENSIONS)]
        [Display(Name = "Documento")]
        public IFormFile Document { get; set; }
    }
}
