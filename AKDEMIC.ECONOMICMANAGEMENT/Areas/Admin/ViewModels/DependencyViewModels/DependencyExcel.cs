using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.DependencyViewModels
{
    public class DependencyExcel
    {
        [Required]
        [StringLength(50)]
        public string Acronym { get; set; }

        [Required]
        [StringLength(250)]
        public string Name { get; set; }
    }
}
