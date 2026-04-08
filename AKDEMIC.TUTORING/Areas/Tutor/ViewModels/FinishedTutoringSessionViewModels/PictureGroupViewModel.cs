using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TUTORING.Areas.Tutor.ViewModels.FinishedTutoringSessionViewModels
{
    public class PictureGroupViewModel
    {
        [DataType(DataType.Upload)]
        [Extensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.FILE_EXTENSIONS)]
        public IFormFile Picture { get; set; }
        [DataType(DataType.Upload)]
        [Extensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.FILE_EXTENSIONS)]
        public IFormFile File { get; set; }
    }
}
