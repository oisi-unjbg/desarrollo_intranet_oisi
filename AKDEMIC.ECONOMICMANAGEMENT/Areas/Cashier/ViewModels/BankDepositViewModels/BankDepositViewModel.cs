using AKDEMIC.CORE.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.BankDepositViewModels
{
    public class BankDepositViewModel
    {
        public Guid? Id { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "NÚMERO", Prompt = "Escriba el número aquí")]
        public string Number { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "CUENTA", Prompt = "Seleccione la cuenta aquí")]
        public Guid CurrentAccountId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "FECHA", Prompt = "Eliga la fecha aquí")]
        public string Date { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "MONTO", Prompt = "Escriba el monto aquí")]
        public decimal Amount { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "DESCRIPCIÓN", Prompt = "Escriba la descripción aquí")]
        public string Description { get; set; }
    }
}
