using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.INSTITUTIONALAGENDA.Areas.Admin.ViewModels.MenuManagmentViewModels
{
    public class EditEventViewModel
    {
        public Guid Id { get; set; }
        [Required]
        [Display(Name = "Nombre", Prompt = "Ingrese el nombre")]
        public string Name { get; set; }
        [Required]
        [Display(Name = "Descripción", Prompt = "Ingrese la descripción")]
        public string Description { get; set; }
        [Display(Name = "Imagen", Prompt = "Seleccione la imagen")]
        public IFormFile Pic { get; set; }
        public string PicUrl { get; set; }
        [Required]
        [Display(Name = "Tipo de evento", Prompt = "Seleccione tipo de evento")]
        public byte Type { get; set; }
        [Required]
        [Display(Name = "Inicio del Evento", Prompt = "Seleccione fecha inicio del evento")]
        public string StartDate { get; set; }
        [Required]
        [Display(Name = "Hora inicio del Evento", Prompt = "Seleccione hora inicio del evento")]
        public string StartTime { get; set; }
        [Required]
        [Display(Name = "Fin del Evento", Prompt = "Seleccione fecha fin del evento")]
        public string EndDate { get; set; }
        [Display(Name = "Hora fin del Evento", Prompt = "Seleccione hora fin del evento")]
        public string EndTime { get; set; }
        [Display(Name = "Inicio de Inscripción", Prompt = "Seleccione fecha inicio de inscripción")]
        public string InscriptionStartDate { get; set; }
        [Display(Name = "Fin de Inscripción", Prompt = "Seleccione fecha fin de inscripción")]
        public string InscriptionEndDate { get; set; }
        [Display(Name = "Hora inicio de Inscripción", Prompt = "Seleccione fecha inicio de inscripción")]
        public string InscriptionStartTime { get; set; }
        [Display(Name = "Hora fin de Inscripción", Prompt = "Seleccione fecha fin de inscripción")]
        public string InscriptionEndTime { get; set; }
        [Display(Name = "Lugar", Prompt = "Indique el lugar del evento")]
        public string Place { get; set; }
        [Display(Name = "Dirigido a", Prompt = "Ingrese a quién va dirigido")]
        public string DirectedTo { get; set; }
        [Display(Name = "Expositor", Prompt = "Ingrese el expositor")]
        public string Exhibitor { get; set; }
        [Display(Name = "Requisitos", Prompt = "Ingrese los requisitos")]
        public string Requiremetes { get; set; }
        [Display(Name = "Organizador", Prompt = "Ingrese el organizador")]
        public string Organizer { get; set; }
        [Display(Name = "¿Es libre?", Prompt = "Indique si es libre")]
        public bool IsFree { get; set; }
        [Range(1, 10000)]
        [Display(Name = "Costo", Prompt = "Indique el costo en nuevos soles S/.")]
        public decimal Cost { get; set; }
        [Display(Name = "Contacto de Informes", Prompt = "Ingrese el contacto")]
        public string InfoContact { get; set; }
    }
}
