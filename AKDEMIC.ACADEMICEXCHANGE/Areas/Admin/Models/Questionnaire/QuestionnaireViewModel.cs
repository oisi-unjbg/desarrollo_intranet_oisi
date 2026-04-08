using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.Questionnaire
{
    public class QuestionnaireViewModel
    {
        public Guid Id { get; set; }
        public Guid ScholarshipId { get; set; }
        [Display(Name = "Beca")]
        public string ScholarshipName { get; set; }

        [Display(Name = "Dirigido")]
        public string TargetName { get; set; }

        public bool CanEdit { get; set; }
    }
}
