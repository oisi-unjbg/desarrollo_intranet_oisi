using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.JOBEXCHANGE.Areas.Company.ViewModels.AgreementFormatViewModels
{
    public class AgreementFormatViewModel
    {
        [Required]
        [StringLength(300)]
        [Display(Name = "Título", Prompt = "Título")]
        public string Title { get; set; }

        [Required]
        [DataType(DataType.Upload, ErrorMessage = "La extensión no es valida")]
        [Extensions("pdf,doc,docx", ErrorMessage = "La extensión no es valida")]
        [Display(Name = "Archivo", Prompt = "Archivo")]
        public IFormFile File { get; set; }
    }

    public class AgreementFormatUpdateViewModel
    {
        public Guid AgreementFormatId { get; set; }

        [Required]
        [StringLength(300)]
        [Display(Name = "Título", Prompt = "Título")]
        public string Title { get; set; }

        public IFormFile File { get; set; }
    }
}
