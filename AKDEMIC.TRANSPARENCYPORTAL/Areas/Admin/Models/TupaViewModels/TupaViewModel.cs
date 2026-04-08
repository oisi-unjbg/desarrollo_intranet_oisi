using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.TupaViewModels
{
    public class TupaViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Nombre del archivo")]
        public string Title { get; set; }

        [Display(Name = "Descripción")]
        public string Description { get; set; }

        public string Url { get; set; }

        [Display(Name = "Archivo adjunto")]
        public IFormFile File { get; set; }
    }
}
