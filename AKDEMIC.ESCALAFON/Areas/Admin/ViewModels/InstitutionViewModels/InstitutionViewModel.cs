using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.InstitutionViewModels
{
    public class InstitutionViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [Display(Name = "Nombre")]
        public string Name { get; set; }

        [Display(Name = "Se encuentra en la Top 1000")]
        public bool IsTop1000 { get; set; }

        public byte InstitutionType { get; set; }
    }

    public class InstitutionExcelViewModel
    {
        public string Name { get; set; }
        public bool IsTop1000 { get; set; }
        public byte InstitutionType { get; set; }
    }
}
