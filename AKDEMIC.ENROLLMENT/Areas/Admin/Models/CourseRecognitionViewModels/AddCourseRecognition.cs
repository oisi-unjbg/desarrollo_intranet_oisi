using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Overrides;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.CourseRecognitionViewModels
{
    public class AddCourseRecognition
    {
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
    }
}
