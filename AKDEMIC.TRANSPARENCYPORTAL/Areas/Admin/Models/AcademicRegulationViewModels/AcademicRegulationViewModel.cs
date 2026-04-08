using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.AcademicRegulationViewModels
{
    public class AcademicRegulationViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Titulo", Prompt = "Titulo")]
        public string Title { get; set; }

        [Display(Name = "Reglamento Acedémico")]
        public string Url { get; set; }

        [Extensions("pdf", ErrorMessage = "Debe seleccionar un archivo pdf")]
        [Display(Name = "Archivo PDF")]
        public IFormFile Pdf { get; set; }
        public bool IsLink { get; set; }
    }
}
