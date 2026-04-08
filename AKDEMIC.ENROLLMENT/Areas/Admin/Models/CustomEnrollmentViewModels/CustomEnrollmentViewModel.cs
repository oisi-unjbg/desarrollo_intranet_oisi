using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.CustomEnrollmentViewModels
{
    public class CustomEnrollmentViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Career { get; set; }

        public string Faculty { get; set; }

        public string Code { get; set; }

        [Display(Name = "Max. créditos")]
        public decimal CreditsLimit { get; set; }

        [Display(Name = "Matrícula especial")]
        public bool Special { get; set; }

        [Display(Name = "Habilitar rectificación de matrícula")]
        public bool Rectification { get; set; }

        [Display(Name = "Habilitar matrícula en línea")]
        public bool IsOnline { get; set; }

        [Display(Name = "Observaciones")]
        public string Observations { get; set; }


        [DataType(DataType.Upload)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.DOCUMENTS, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.FILE_EXTENSIONS)]
        [Display(Name = "Archivo", Prompt = "Archivo")]
        public IFormFile File { get; set; }

        public string FileUrl { get; set; }
    }
}
