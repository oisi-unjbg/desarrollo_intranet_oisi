using AKDEMIC.TUTORING.Helpers;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TUTORING.ViewModels.TutoringSuggestionsViewModel
{
    public class TutoringSuggestionViewModel
    {
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Título", Prompt = "Título")]
        public string Title { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Mensaje", Prompt = "Mensaje")]
        public string Message { get; set; }
    }
}
