using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.SurveyVIewModels
{
    public class SurveyItemViewModel
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [Display(Name = "Sección")]
        public string Title { get; set; }

        public bool IsLikert { get; set; }
    }
}
