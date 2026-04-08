using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.TermViewModels
{
    public class AddTermViewModel : TermViewModel
    {
        [Required]
        [Display(Name = "Año")]
        [Range(1900, 3000, ErrorMessage = "Ingrese un año correcto")]
        public int Year { get; set; }

        [Required]
        [Display(Name = "Ciclo")]
        [Range(0, 10, ErrorMessage = "Ingrese un ciclo correcto")]
        public string Number { get; set; }
    }
}
