using AKDEMIC.VISITMANAGEMENT.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.VISITMANAGEMENT.Areas.Admin.Models.Visit
{
    public class VisitViewModel
    {
        public Guid? Id { get; set; }
        [Display(Name = "Fecha / Hora de Visita")]
        public string VisitDate { get; set; }
        [Display(Name = "Motivo / Razón")]
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        public string Reason { get; set; }
        [Display(Name = "Dependencia")]
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        public Guid DependencyId { get; set; }
        public string DependencyName { get; set; }
        [Display(Name = "Usuario a Visitar")]
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        public string UserToVisitId { get; set; }
        public string UserToVisitName { get; set; }

        //VISITOR INFORMATION
        [Display(Name = "Tipo")]
        public byte Type { get; set; }
        [Display(Name = "RUC de la Empresa")]
        public string CompanyRUC { get; set; }

        //EXTERNALUSER
        [Display(Name = "Nombre")]
        public string Name { get; set; }
        [Display(Name = "Apellido Materno")]
        public string MaternalSurname { get; set; }
        [Display(Name = "Apellido Paterno")]
        public string PaternalSurname { get; set; }
        [Display(Name = "Dni")]
        public string Dni { get; set; }
        [Display(Name = "Cargo")]
        public string WorkPosition { get; set; }
    }
}
