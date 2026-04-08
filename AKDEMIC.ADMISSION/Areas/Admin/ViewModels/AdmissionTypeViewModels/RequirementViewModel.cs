using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.AdmissionTypeViewModels
{
    public class RequirementViewModel
    {
        public Guid Id { get; set; }

        public Guid AdmissionTypeId { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Nombre", Prompt = "Nombre del requerimiento del tipo de admisión")]
        public string Name { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Opcional")]
        public bool IsOptional { get; set; } = false;
    }
}
