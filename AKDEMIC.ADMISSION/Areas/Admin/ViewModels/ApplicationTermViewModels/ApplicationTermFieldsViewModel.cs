using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.ApplicationTermViewModels
{
    public class ApplicationTermFieldsViewModel
    {
        [Required]
        [Display(Name = "Nombre")]
        public string Description { get; set; }
        [Required]
        [Display(Name = "Fecha inicio")]
        public string StartDate { get; set; }

        [Required]
        [Display(Name = "Fecha fin")]
        public string EndDate { get; set; }
        //
        [Display(Name = "Inicio extemporánea")]
        public string ExtraStartDate { get; set; }

        [Display(Name = "Fin extemporánea")]
        public string ExtraEndDate { get; set; }
        //
        [Required]
        [Display(Name = "Periodo académico")]
        public Guid TermId { get; set; }

        [Required]
        [Display(Name = "Inicio inscripciones")]
        public string InscriptionStartDate { get; set; }

        [Required]
        [Display(Name = "Fin inscripciones")]
        public string InscriptionEndDate { get; set; }

        [Required]
        [Display(Name = "Publicación de resultados")]
        public string PublicationDate { get; set; }

        [Display(Name = "Habilitar reinscripción")]
        public bool AllowReinscription { get; set; } = false;

        [Display(Name = "Días para reinscripción", Prompt = "Reinscripción")]
        public int ReinscriptionDays { get; set; } = 0;
    }
}
