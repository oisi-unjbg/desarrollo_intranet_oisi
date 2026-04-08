using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.TermViewModels
{
    public class TermViewModel
    {
        [Required]
        [Display(Name = "Nota mínima")]
        [Range(0.0, 20.0, ErrorMessage = "Ingrese una nota correcta")]
        public decimal MinGrade { get; set; }

        [Required]
        [Display(Name = "Inicio del periodo")]
        public string StartDate { get; set; }

        [Required]
        [Display(Name = "Fin del periodo")]
        public string EndDate { get; set; }

        [Required]
        [Display(Name = "Inicio de matrícula")]
        public string EnrollmentStartDate { get; set; }

        [Required]
        [Display(Name = "Fin de matrícula")]
        public string EnrollmentEndDate { get; set; }

        [Required]
        [Display(Name = "Inicio de pre-matrícula")]
        public string PreEnrollmentStartDate { get; set; }

        [Required]
        [Display(Name = "Fin de pre-matrícula")]
        public string PreEnrollmentEndDate { get; set; }

        [Required]
        [Display(Name = "Inicio de clases")]
        public string ClassStartDate { get; set; }

        [Required]
        [Display(Name = "Fin de clases")]
        public string ClassEndDate { get; set; }
        
        [Required]
        [Display(Name = "Inicio de matrícula extemporánea")]
        public string ComplementaryEnrollmentStartDate { get; set; }

        [Required]
        [Display(Name = "Fin de matrícula extemporánea")]
        public string ComplementaryEnrollmentEndDate { get; set; }

        [Required]
        [Display(Name = "Inicio del Periodo de Rectificación de Matrícula")]
        public string RectificationStartDate { get; set; }

        [Required]
        [Display(Name = "Fin del Periodo de Rectificación de Matrícula")]
        public string RectificationEndDate { get; set; }

        [Required]
        [Display(Name = "Max. faltas (%)")]
        [Range(0, 100, ErrorMessage = "Ingrese un procentaje correcto")]
        public float AbsencePercentage { get; set; }
        
        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Resolución", Prompt = "N° resolución")]
        public string Resolution { get; set; }

        [DataType(DataType.Date)]
        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Fecha de emisión", Prompt = "Fecha de emisión")]
        public string ResolutionDate { get; set; }

        [Extensions("pdf", ErrorMessage = "Debe seleccionar un archivo pdf")]
        [Display(Name = "Archivo PDF")]
        public IFormFile ResolutionFile { get; set; }
        public string ResolutionFileUrl { get; set; }

        [Display(Name = "¿Es ciclo de verano?")]
        public bool IsSummer { get; set; } = false;
    }
}
