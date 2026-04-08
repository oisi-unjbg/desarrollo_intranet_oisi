using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.InstitutionalWelfareSurveyViewModels
{
    public class QuestionnaireViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Nombre Ficha")]
        public string TargetName { get; set; }
        [Display(Name = "Estado")]
        public bool CanEdit { get; set; }
        public Guid CategorizationLevelHeaderId { get; set; }
    }
}
