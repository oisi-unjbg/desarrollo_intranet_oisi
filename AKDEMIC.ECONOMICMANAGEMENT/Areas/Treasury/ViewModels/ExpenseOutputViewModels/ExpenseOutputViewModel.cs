using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.ExpenseOutputViewModels
{
    public class ExpenseOutputViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Descripción / Motivo")]
        public string Description { get; set; }

        [Display(Name = "Monto")]
        public decimal Amount { get; set; }

        [Display(Name = "Centro de costos")]
        public Guid DependencyId { get; set; }

        [Display(Name = "Responsable")]
        public string UserId { get; set; }
    }
}
