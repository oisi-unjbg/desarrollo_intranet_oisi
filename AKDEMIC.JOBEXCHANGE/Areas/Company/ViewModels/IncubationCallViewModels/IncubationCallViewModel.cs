using AKDEMIC.JOBEXCHANGE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.JOBEXCHANGE.Areas.Company.ViewModels.IncubationCallViewModels
{
    public class IncubationCallViewModel
    {
        public Guid Id { get; set; }
        public string Description { get; set; }
        public string UserId { get; set; }
        [DataType(DataType.Upload)]
        [Extensions("pdf", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.FILE_EXTENSIONS)]
        [Display(Name = "Documento de incubación")]
        public IFormFile Document { get; set; }
        public string ArchiveNameDisplay { get; set; }
        public string DocumentFileString { get; set; }
        public bool HasDocument { get; set; }
    }
}
