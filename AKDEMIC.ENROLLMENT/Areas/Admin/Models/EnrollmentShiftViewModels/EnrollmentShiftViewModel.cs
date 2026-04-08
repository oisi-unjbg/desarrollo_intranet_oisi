using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentShiftViewModels
{
    public class EnrollmentShiftViewModel
    {
        public Guid? EnrollmentShiftId { get; set; }

        public string Term { get; set; }

        public List<CareerShiftViewModel> CareerShifts { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Resolución", Prompt = "N° resolución")]
        public string Resolution { get; set; }

        [DataType(DataType.Date)]
        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Fecha de emisión", Prompt = "Fecha de emisión")]
        public string ResolutionDate { get; set; }

        [Extensions("pdf", ErrorMessage = "Debe seleccionar un archivo pdf")]
        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Archivo PDF")]
        public IFormFile ResolutionFile { get; set; }
    }
}
