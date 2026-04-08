using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.InstitutionalActivityViewModels
{
    public class ActivityViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Título a mostrar")]
        public string Title { get; set; }

        [Display(Name = "Contenido de la página")]
        public string Content { get; set; }
    }
}
