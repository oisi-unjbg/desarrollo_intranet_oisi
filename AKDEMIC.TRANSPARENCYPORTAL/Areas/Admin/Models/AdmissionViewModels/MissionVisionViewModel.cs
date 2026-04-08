using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.AdmissionViewModels
{
    public class MissionVisionViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Titulo", Prompt = "Titulo")]
        public string Title { get; set; }

        [Display(Name = "Contenido", Prompt = "Contenido")]
        public string Content { get; set; }

        [Display(Name = "Imagen", Prompt = "Imagen")]
        public string Url { get; set; }

        public IFormFile Image { get; set; }
        public int Type { get; set; }

        //Archivo Adjunto
        public IFormFile File { get; set; }
        public string UrlFile { get; set; }
    }
}
