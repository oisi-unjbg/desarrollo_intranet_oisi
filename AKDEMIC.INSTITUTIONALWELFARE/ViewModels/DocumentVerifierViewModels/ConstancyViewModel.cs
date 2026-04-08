using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.INSTITUTIONALWELFARE.ViewModels.DocumentVerifierViewModels
{
    public class ConstancyViewModel
    {
        [Display(Name = "Tipo de Documento")]
        public string Type { get; set; }
        [Display(Name = "Estudiante")]
        public string Student { get; set; }
        [Display(Name = "Carrera")]
        public string Career { get; set; }
        [Display(Name = "Facultad")]
        public string Faculty { get; set; }
    }
}
