using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.SurveyVIewModels
{
    public class SurveyDetailAndQuestions
    {
        public Guid Id { get; set; }

        [Display(Name = "Nombre")]
        public string Name { get; set; }

        [Display(Name = "Descripción")]
        public string Description { get; set; }

        [Display(Name = "Escuela Profesional")]
        public Guid? CareerId { get; set; }

        [Display(Name = "Código")]
        public string Code { get; set; }

        [Display(Name = "Fecha de publicación")]
        public string PublicationDate { get; set; }

        [Display(Name = "Fecha de finalización")]
        public string FinishDate { get; set; }

        [Display(Name = "Sección")]
        public string Title { get; set; }
    }
}
