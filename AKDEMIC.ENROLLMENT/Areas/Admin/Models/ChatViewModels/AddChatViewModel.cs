using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Helpers;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.ChatViewModels
{
    public class AddChatViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Estudiante", Prompt = "Seleccione un estudiante")]
        public string UserId { get; set; }
    }
}
