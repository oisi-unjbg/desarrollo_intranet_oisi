using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.LivingCost
{
    public class LivingCostViewModel
    {
        public Guid Id { get; set; }
        [Display(Name ="Descripción")]
        [StringLength(350, ErrorMessage = "{0} no puede tener más de {1} caracteres")]
        [Required(ErrorMessage = "Este campo es requerido")]
        public string Description { get; set; }

        [Display(Name = "Documento")]
        [Required(ErrorMessage = "Este campo es requerido")]
        public IFormFile DocumentFile { get; set; }

        public string UrlFile { get; set; }
    }
}
