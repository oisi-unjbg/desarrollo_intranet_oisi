using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.SectionGroupViewModels
{
    public class SectionGroupViewModel
    {
        public Guid? Id { get; set; }
        [Display(Name = "Código", Prompt ="Ingresar Código")]
        public string Code { get; set; }
        [Display(Name = "Descripción", Prompt = "Ingresar Descripción")]
        public string Description { get; set; }
    }
}
