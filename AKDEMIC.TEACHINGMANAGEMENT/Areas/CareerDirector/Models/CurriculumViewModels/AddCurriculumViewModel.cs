using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.CareerDirector.Models.CurriculumViewModels
{
    public class AddCurriculumViewModel
    {
        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Carrera", Prompt = "Seleccione una carrera")]
        public Guid CareerId { get; set; }

        //[Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Programa Académico", Prompt = "Seleccione un programa")]
        public Guid? AcademicProgramId { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Resolución", Prompt = "N° resolución")]
        public string CreationResolution { get; set; }

        [DataType(DataType.Date)]
        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Fecha de emisión", Prompt = "Fecha de emisión")]
        public string CreationResolutionDate { get; set; }

        [Extensions("pdf", ErrorMessage = "Debe seleccionar un archivo pdf")]
        [Display(Name = "Archivo PDF")]
        public IFormFile CreationResolutionFile { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Resolución", Prompt = "N° resolución")]
        public string AprobeResolution { get; set; }

        [DataType(DataType.Date)]
        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Fecha de emisión", Prompt = "Fecha de emisión")]
        public string AprobeResolutionDate { get; set; }

        [Extensions("pdf", ErrorMessage = "Debe seleccionar un archivo pdf")]
        [Display(Name = "Archivo PDF")]
        public IFormFile AprobeResolutionFile { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Régimen de estudios", Prompt = "Régimen de estudios")]
        public byte StudyRegime { get; set; }

        [DataType(DataType.Date)]
        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Inicio de vigencia", Prompt = "Inicio de vigencia")]
        public string ValidityStart { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Término de vigencia", Prompt = "Término de vigencia")]
        public string ValidityEnd { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Créditos electivos", Prompt = "Créditos electivos")]
        public int ElectiveCredits { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Créditos extracurriculares", Prompt = "Créditos extracurriculares")]
        public int ExtracurricularCredits { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Horas de prácticas requeridas", Prompt = "Horas prácticas pre-profesionales")]
        public int ProfessionalPracticeHours { get; set; }

        //
        [Display(Name = "Competencias Generales", Prompt = "Competencias Generales")]
        public string GeneralSkills { get; set; }
        [Display(Name = "Competencias Específicas", Prompt = "Competencias Específicas")]
        public string SpecificSkills { get; set; }
        [Display(Name = "Grado Académico", Prompt = "Grado Académico")]
        public string AcademicDegree { get; set; }

        public SelectList StudyRegimes { get; set; }
    }
}
