using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.CompetitionViewModels
{
    public class CompetitionViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Titulo", Prompt = "Titulo")]
        public  string Title { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el '{0}'")]
        [Display(Name = "Fecha de Publicación", Prompt = "Fecha de Publicación")]
        public  string PublishDate { get; set; }

        [Display(Name = "Enlace Externo", Prompt = "Enlace Externo")]
        public string ExternalLink { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el '{0}'")]
        [Display(Name = "Tipo", Prompt = "Tipo")]
        public int Type { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el '{0}'")]
        [Display(Name = "Estado", Prompt = "Estado")]
        public int State { get; set; }
    }

    public class CompetitionFileViewModel
    {
        public Guid CompetitionId { get; set; }

        //CompetitionFileId
        public Guid CompetitionFileId { get; set; }

        [Extensions("pdf,doc,docx,xls,xlsx", ErrorMessage = "Debe seleccionar un archivo pdf,docx,doc,xls o xls")]
        [Display(Name = "Archivo")]
        public IFormFile CompetitionFile { get; set; }

        [Display(Name = "Archivo de convocatoria")]
        public string CompetitionFileUrl { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Tipo de Archivo")]
        public int FileType { get; set; }
    }
}
