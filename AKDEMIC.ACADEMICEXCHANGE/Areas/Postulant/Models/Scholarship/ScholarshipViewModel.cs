using AKDEMIC.ACADEMICEXCHANGE.Helpers;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Postulant.Models.Scholarship
{
    public class ScholarshipViewModel
    {
        public Guid? Id { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre", Prompt = "Ingrese nombre de la beca.")]
        public string Name { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Dirigido")]
        public byte Target { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Programas", Prompt = "Seleccione programa.")]
        public string Programs { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Requerimientos", Prompt = "Ingrese Requerimientos.")]
        public string Requirements { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fecha de Inicio", Prompt = "Ingrese de Inicio.")]
        public string StartDate { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fecha Fin", Prompt = "Ingrese Fecha Fin.")]
        public string EndDate { get; set; }
        [Display(Name = "Banner", Prompt = "Seleccionar banner.")]
        public IFormFile Banner { get; set; }
        [Display(Name = "Observaciones", Prompt = "Ingrese sus comentarios.")]
        public string Commentary { get; set; }
        [Display(Name = "Periodo Académico", Prompt = "Seleccionar periodo académico")]
        public string TermName { get; set; }
        [Display(Name = "Escuela Profesional", Prompt = "Seleccionar esuclea")]
        public string CareerName { get; set; }
        [Display(Name = "Facultad", Prompt = "Seleccionar facultad")]
        public string FacultyName { get; set; }
        public string BannerUrl { get; set; }
        public List<ScholarshipFileViewModel> Files { get; set; }
        public bool EditBanner { get; set; }
        public byte Status { get; set; }
        public bool HasPostulated { get; set; }
        public bool? PostulationIsCompleted { get; set; }
        public byte? PostulationStatus { get; set; }
        public bool? Admitted { get; set; }
        public bool CanEdit { get; set; }

        public Guid? PostulationId { get; set; }
    }
}
