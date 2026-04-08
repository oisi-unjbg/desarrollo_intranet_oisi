using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TUTORING.Areas.Tutor.ViewModels.TutoringAssistanceViewModels
{
    public class TutoringSessionViewModel
    {
        public Guid Id { get; set; }
        public string Topic { get; set; }

        public string Date { get; set; }

        public string StartTime { get; set; }

        public string EndTime { get; set; }

        public string Classroom { get; set; }

        public string Building { get; set; }

        public string Campus { get; set; }

        public string Observation { get; set; }

        public bool IsMultiple { get; set; }

        public bool IsImage { get; set; }

        [Display(Name = "Foto")]
        public string UrlGroup { get; set; }
        [Display(Name = "Archivo")]
        public string UrlFileSession { get; set; }

        [DataType(DataType.Upload)]
        [Extensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.FILE_EXTENSIONS)]
        [Display(Name = "Archivo")]
        public IFormFile File { get; set; }

        [DataType(DataType.Upload)]
        [Extensions("doc,docx,pdf,jpeg,jpg,png", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.FILE_EXTENSIONS)]
        [Display(Name = "Foto")]
        public IFormFile Picture { get; set; }
    }
}
