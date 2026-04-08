using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.SurveyManagementViewModels
{
    public class SurveyViewModel: SurveyAddFieldsViewModel
    {     
        [Display(Name = "Sección")]
        public string Title { get; set; }
    }

    public class SurveyAddFieldsViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Nombre")]
        public string Name { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Descripción")]
        public string Description { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Código")]
        public string Code { get; set; }

        [Required(ErrorMessage = "Debe seleccionar la '{0}'")]
        [Display(Name = "Fecha de publicación")]
        public string PublicationDate { get; set; }

        [Required(ErrorMessage = "Debe seleccionar la '{0}'")]
        [Display(Name = "Fecha de finalización")]
        public string FinishDate { get; set; }
    }
}
