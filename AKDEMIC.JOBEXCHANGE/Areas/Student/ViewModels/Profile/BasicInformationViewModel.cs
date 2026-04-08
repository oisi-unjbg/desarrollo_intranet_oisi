using AKDEMIC.JOBEXCHANGE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.JOBEXCHANGE.Areas.Student.ViewModels.Profile
{
    public class BasicInformationViewModel
    {
        public string UserId { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Birthday { get; set; }
        public string Address { get; set; }
        public byte CivilStatusByte { get; set; }
        [DataType(DataType.Upload)]
        [Extensions("jpg,jpeg,png", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.FILE_EXTENSIONS)]
        [Display(Name = "Foto")]
        public IFormFile Picture { get; set; }
    }
}
