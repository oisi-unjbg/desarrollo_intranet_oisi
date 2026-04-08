using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.ENTITIES.Models.Intranet;
using Microsoft.AspNetCore.Http;
namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.EventViewModels
{
    public class EventViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Nombre", Prompt = "Nombre del evento")]
        public string Name { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Descripción", Prompt = "Descripción del evento")]
        public string Description { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Lugar", Prompt = "Lugar del evento")]
        public string Place { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Costo", Prompt = "Costo del evento")]
        public decimal Cost { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Tipo", Prompt = "Tipo de evento")]
        public Guid Type { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Fecha del evento", Prompt = "Fecha del evento")]
        public string EventDate { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Fecha de inscripción", Prompt = "Fecha de inscripción")]
        public string RegistrationStartDate { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Fecha de finalización", Prompt = "Fecha de finalización")]
        public string RegistrationEndDate { get; set; }

        [Display(Name = "Roles")]
        public List<string> SelectedRoles { get; set; }
        public string SelectedRoles2 { get; set; }

        [Display(Name = "Escuela Profesional")]
        public List<Guid> SelectedCareers { get; set; }
        public string SelectedCareers2 { get; set; }

        [Display(Name = "Url del Video", Prompt = "Ingresar URL")]
        public string UrlVideo { get; set; }

        [Display(Name = "Es Público", Prompt = "Es Público")]
        public bool IsPublic { get; set; }
        [Display(Name = "Tiene Certificación", Prompt = "Tiene Certificación")]
        public bool HasCertification { get; set; }

        [Display(Name = "Título del Certificado", Prompt = "Título del Certificado")]
        public string CertificationTitle { get; set; }

        [Display(Name = "Descripción del Certificado", Prompt = "Descripción del Certificado")]
        public string CertificationContent { get; set; }

        [DataType(DataType.Upload)]
        public IFormFile File { get; set; }

        public string Path { get; set; }

        public ICollection<EventType> EventTypes { get; set; }
        public List<FileViewModel> EventFiles { get; set; }
    }
}
