using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.FinancialExecutionViewModels
{
    public class EditViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [Display(Name = "Nombre del reporte")]
        public string Name { get; set; }
    }
}
