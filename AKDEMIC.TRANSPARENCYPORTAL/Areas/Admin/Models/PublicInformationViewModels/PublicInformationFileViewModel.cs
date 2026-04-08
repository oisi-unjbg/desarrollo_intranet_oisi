using AKDEMIC.TRANSPARENCYPORTAL.Helpers;
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.PublicInformationViewModels
{
    public class PublicInformationFileViewModel
    {
        public Guid Id { get; set; }
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre del archivo")]
        public string Name { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.NOT_VALID)]
        [Display(Name = "Archivo")]
        public IFormFile File { get; set; }
        public bool IsLink { get; set; }
        public string Url { get; set; }
    }
}
