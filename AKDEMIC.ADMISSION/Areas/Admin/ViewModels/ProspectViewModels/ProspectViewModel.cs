using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.ProspectViewModels
{
    public class ProspectViewModel
    {
        [Required]
        [Display(Name = "Inicio")]
        public int Start { get; set; }
        [Required]
        [Display(Name = "Fin")]
        public int End { get; set; }

        public Guid? ConceptId { get; set; }
        public Guid ApplicationTermId { get; set; }

        public IFormFile File { get; set; }
        public string FileUrl { get; set; }
    }
}
