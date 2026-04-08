using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.FacultyViewModels
{
    public class FacultyViewModel
    {
        public Guid? Id { get; set; }

        [Display(Name = "Código")]
        public string Code { get; set; }

        [Display(Name = "Código Sunedu")]
        public string SuneduCode { get; set; }

        [Required]
        [StringLength(10)]
        [Display(Name = "Abreviatura")]
        public string Abbreviation { get; set; }

        [Required]
        [Display(Name = "Nombre")]
        public string Name { get; set; }

        [Required]
        [Display(Name = "Resolución decanal")]
        public string DecanalResolution { get; set; }

        [Display(Name = "Archivo adjunto")]
        public IFormFile DecanalResolutionFile { get; set; }

        [Required]
        [Display(Name = "Resolución rectoral")]
        public string RectoralResolution { get; set; }

        [Display(Name = "Archivo adjunto")]
        public IFormFile RectoralResolutionFile { get; set; }

        [Display(Name = "Vigencia")]
        public bool IsValid { get; set; }
    }
}
