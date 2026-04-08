using AKDEMIC.PREUNIVERSITARY.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Admin.ViewModels.PreuniversitaryCourseViewModels
{
    public class PreuniversitaryCourseViewModel
    {
        [Display(Name = "Id")]
        public Guid? Id { get; set; }

        public Guid CareerId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Código")]
        public string Code { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fecha de Inicio")]
        public string Name { get; set; }

        
    }
}
