using AKDEMIC.ENROLLMENT.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.ClassroomViewModels
{
    public class ClassroomViewModel
    {
        public Guid? Id { get; set; }

        [Display(Name = "Sede", Prompt = "Sede")]
        public Guid CampusId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Ubicación", Prompt = "Ubicación")]
        public Guid BuildingId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Descripción", Prompt = "Descripción")]
        public string Description { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(minimum: 1, maximum: int.MaxValue, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.RANGE)]
        [Display(Name = "Capacidad", Prompt = "Capacidad")]
        public int Capacity { get; set; }
        
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Tipo de Aula", Prompt = "Tipo de Aula")]
        public Guid ClassroomTypeId { get; set; }
        [Display(Name = "Facultad", Prompt = "Facultad")]
        public Guid? FacultyId { get; set; }

        [Display(Name = "¿Está Activo?")]
        public bool Status { get; set; }


        [Display(Name = "Nro. Ambiente", Prompt = "Nro. Ambiente")]
        public int Number { get; set; }

        [Display(Name = "Cod. Aula", Prompt = "Cod. Aula")]
        public string Code { get; set; }

        [Display(Name = "Piso", Prompt = "Piso")]
        public int Floor { get; set; }

        [Display(Name ="Dirección IP")]
        public string IPAddress { get; set; }
    }
}
