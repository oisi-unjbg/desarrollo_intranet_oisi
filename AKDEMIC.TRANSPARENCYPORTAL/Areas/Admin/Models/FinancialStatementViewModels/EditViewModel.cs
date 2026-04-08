using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.FinancialStatementViewModels
{
    public class EditViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Título a mostrar")]
        public string Name { get; set; }

        [Display(Name = "Contenido de la página")]
        public string Content { get; set; }
    }
}
