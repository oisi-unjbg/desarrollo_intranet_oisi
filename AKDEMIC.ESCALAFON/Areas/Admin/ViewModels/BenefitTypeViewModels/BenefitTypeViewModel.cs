using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.BenefitTypeViewModels
{
    public class BenefitTypeViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [Display(Name = "Nombre")]
        public string Name { get; set; }
    }
}
