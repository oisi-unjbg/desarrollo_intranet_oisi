using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.TemplateViewModels
{
    public class GeneralTemplateViewModel
    {
        [Display(Name = "Archivo de carga")]
        public string TemplateFileUrl { get; set; }

        [Extensions("xls,xlsx", ErrorMessage = "Debe seleccionar un archivo xls o xlsx")]
        [Display(Name = "Archivo EXCEL")]
        public IFormFile TemplateFile { get; set; }
    }
}
