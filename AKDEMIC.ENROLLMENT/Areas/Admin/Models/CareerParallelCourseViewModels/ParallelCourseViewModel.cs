using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.CareerParallelCourseViewModels
{
    public class ParallelCourseViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [Display(Name = "Escuela Profesional")]
        public Guid CareerId { get; set; }

        [Required]
        [Display(Name = "Ciclo del estudiante")]
        public byte AcademicYear { get; set; }

        [Required]
        [Display(Name = "Cant. cursos paralelos")]
        public byte Quantity { get; set; }

        [Display(Name = "Aplica para matricula online (estudiantes)")]
        public bool AppliesForStudents { get; set; }

        [Display(Name = "Aplica para matricula coordinadores")]
        public bool AppliesForAdmin { get; set; }
    }
}
