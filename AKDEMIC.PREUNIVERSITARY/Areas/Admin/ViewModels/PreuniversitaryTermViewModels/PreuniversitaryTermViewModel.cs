using AKDEMIC.PREUNIVERSITARY.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Admin.ViewModels.PreuniversitaryTermViewModels
{
    public class PreuniversitaryTermViewModel
    {
        [Display(Name = "Id")]
        public Guid? Id { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fecha de Inicio", Prompt = "Fecha de Inicio")]
        public string StartDate { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fecha de Fin", Prompt = "Fecha de Fin")]
        public string EndDate { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Inicio de Clases", Prompt = "Inicio de Clases")]
        public string ClassStartDate { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fin de Clases", Prompt = "Fin de Clases")]
        public string ClassEndDate { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Año", Prompt = "Año")]
        public int Year { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Número", Prompt = "Número")]
        public int Order { get; set; }


        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Inicio de Postulaciones", Prompt = "Inicio de Postulaciones")]
        public string PostulantStartDate { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fin de Postulaciones", Prompt = "Fin de Postulaciones")]
        public string PostulantEndDate { get; set; }
    }
}
