using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.TermViewModels
{
    public class EditTermViewModel : TermViewModel
    {
        public Guid Id { get; set; }
        
        [Display(Name = "Periodo académico")]
        public string Name { get; set; }

        public bool IsIntegrated { get; set; } = true;
    }
}
