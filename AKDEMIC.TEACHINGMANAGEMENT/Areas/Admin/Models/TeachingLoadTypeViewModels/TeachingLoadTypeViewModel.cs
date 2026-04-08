using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeachingLoadTypeViewModels
{
    public class TeachingLoadTypeViewModel
    {
        [Display(Name = "Id")]
        public Guid? Id { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre", Prompt = "Nombre")]
        public string Name { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Categoría", Prompt = "Categoría")]
        public int Category { get; set; }

        [Display(Name = "¿Habiltiado?", Prompt = "Habilitado")]
        public bool Enabled { get; set; }
    }
}
