using AKDEMIC.TUTORING.Helpers;
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TUTORING.Areas.Admin.ViewModels.TutoringProblemViewModels
{
    public class TutoringProblemFileViewModel
    {
        [Display(Name = "Id")]
        public Guid? IdProblemFile { get; set; }

        [Display(Name = "Problema")]
        public Guid ProblemId { get; set; }

        [Display(Name = "Archivo", Prompt = "Archivo")]
        public IFormFile File { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre", Prompt = "Nombre")]
        public string Name { get; set; }

        [Display(Name = "Url Enalce", Prompt = "www.google.com")]
        public string Url { get; set; }

        [Display(Name = "Tipo", Prompt = "Tipo")]
        public bool IsUrl { get; set; }
    }
}
