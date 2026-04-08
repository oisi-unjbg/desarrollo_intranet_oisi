using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.CourseEquivalence
{
    public class ProcessViewModel
    {
        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        public Guid CurriculumId { get; set; }

        //[Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        //public string Resolution { get; set; }

        //[Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        //public string ResolutionDate { get; set; }

        //[Extensions("pdf", ErrorMessage = "Debe seleccionar un archivo pdf")]
        //[Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        //public IFormFile ResolutionFile { get; set; }
    }
}
