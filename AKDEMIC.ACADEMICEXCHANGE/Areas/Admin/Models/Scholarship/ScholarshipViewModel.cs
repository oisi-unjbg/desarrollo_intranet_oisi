using AKDEMIC.ACADEMICEXCHANGE.Helpers;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.Scholarship
{
    public class ScholarshipViewModel
    {
        public Guid? Id { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre", Prompt = "Ingrese nombre de la convocatoria.")]
        public string Name { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Aplica para")]
        public byte Target { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Tipo", Prompt = "Seleccione tipo.")]
        public byte Programs { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Requerimientos", Prompt = "Ingrese Requerimientos.")]
        public string Requirements { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fecha de Inicio", Prompt = "Ingrese de Inicio.")]
        public string StartDate { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fecha Fin", Prompt = "Ingrese Fecha Fin.")]
        public string EndDate { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Periodo Académico", Prompt = "Seleccione periodo academico.")]
        public Guid TermId { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Escuela Profesional", Prompt = "Seleccione escuela profesional.")]
        public Guid? CareerId { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Facultad", Prompt = "Seleccione facultad.")]
        public Guid? FacultyId { get; set; }
        public string TermName { get; set; }
        [Display(Name = "Banner", Prompt = "Seleccionar banner.")]
        public IFormFile Banner { get; set; }
        public string BannerUrl { get; set; }
        public List<ScholarshipFileViewModel> Files { get; set; }
        public bool EditBanner { get; set; }
        public byte Status { get; set; }
    }
}
