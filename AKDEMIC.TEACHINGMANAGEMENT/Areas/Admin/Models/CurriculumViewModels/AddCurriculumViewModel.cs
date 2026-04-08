using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CurriculumViewModels
{
    public class AddCurriculumViewModel
    {
        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Escuela", Prompt = "Seleccione una escuela")]
        public Guid CareerId { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Código del Plan", Prompt = "Ingrese el código del plan de estudio")]
        public string Code { get; set; }

        //[Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Programa de Estudio", Prompt = "Seleccione un programa")]
        public Guid? AcademicProgramId { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Resolución", Prompt = "N° resolución")]
        public string CreationResolution { get; set; }

        [Display(Name = "Fecha de emisión", Prompt = "Fecha de emisión")]
        public string CreationResolutionDate { get; set; }

        [Extensions("pdf", ErrorMessage = "Debe seleccionar un archivo pdf")]
        [Display(Name = "Archivo PDF")]
        public IFormFile CreationResolutionFile { get; set; }

        [Display(Name = "Resolución", Prompt = "N° resolución")]
        public string AprobeResolution { get; set; }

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
        [Display(Name = "Créditos Obligatorios", Prompt = "Créditos Obligatorios")]
        public int RequiredCredits { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Horas de prácticas requeridas", Prompt = "Horas prácticas pre-profesionales")]
        public int ProfessionalPracticeHours { get; set; }

        //
        [Display(Name = "Competencias Generales", Prompt = "Competencias Generales")]
        public List<Guid> GeneralCompetencies { get; set; } = new List<Guid>();
        [Display(Name = "Competencias Específicas", Prompt = "Competencias Específicas")]
        public List<Guid> SpecificCompetencies { get; set; } = new List<Guid>();
        [Display(Name = "Grado Académico Bachiller", Prompt = "Grado Académico Bachiller")]
        public string AcademicDegreeBachelor { get; set; }

        [Display(Name = "Grado Académico Titulo Profesional", Prompt = "Grado Académico Titulo Profesional")]
        public string AcademicDegreeProfessionalTitle { get; set; }

        public SelectList StudyRegimes { get; set; }
        public bool EnabledCurriculumCompetencie { get; set; }



        [Display(Name = "Resolución de Consejo Universitario", Prompt = "N° resolución")]
        public string UniversityAssemblyResolution { get; set; }

        [Display(Name = "Fecha de emisión", Prompt = "Fecha de emisión")]
        public string UniversityAssemblyResolutionDate { get; set; }

        [Extensions("pdf", ErrorMessage = "Debe seleccionar un archivo pdf")]
        [Display(Name = "Archivo PDF")]
        public IFormFile UniversityAssemblyResolutionFile { get; set; }
        public string UniversityAssemblyResolutionFileStr { get; set; }
        public bool IsEdit { get; set; }
    }
}
