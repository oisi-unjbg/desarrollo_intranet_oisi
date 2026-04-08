using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.VIRTUALDIRECTORY.Areas.Admin.Models.InstitutionalInformationViewModels
{
    public class InstitutionalInformationFieldsViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar el '{0}'")]
        [Display(Name = "Nombre del Área")]
        public Guid DependencyId { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Nombre")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el '{0}'")]
        [Display(Name = "Tipo de Información")]
        public byte TypeId { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Descripción")]
        public string Description { get; set; }

        [Display(Name = "Archivo de información Institucional")]
        public string InformationFileUrl { get; set; }

        [Display(Name = "Fecha de publicación")]
        public string PublishDate { get; set; }

        [Extensions("pdf", ErrorMessage = "Debe seleccionar un archivo pdf")]
        [Display(Name = "Archivo PDF")]
        public IFormFile InformationFile { get; set; }
    }
}
