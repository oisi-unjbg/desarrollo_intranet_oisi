using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Models.CampaignViewModels
{
    public class CampaignViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Debe rellenar los campos señalados")]
        [Display(Name = "Responsable", Prompt = "Responsable")]
        public string UserId { get; set; }

        [Required(ErrorMessage = "Debe rellenar los campos señalados")]
        [Display(Name = "Tema", Prompt = "Tema")]
        public string Topic { get; set; }

        [Required(ErrorMessage = "Debe rellenar los campos señalados")]
        [Display(Name = "Lugar", Prompt = "Lugar")]
        public string Place { get; set; }

        [Required(ErrorMessage = "Debe rellenar los campos señalados")]
        [Display(Name = "Fecha y Hora de Inicio", Prompt = "Fecha y Hora de Inicio")]
        public string DateInitTime { get; set; }

        [Required(ErrorMessage = "Debe rellenar los campos señalados")]
        [Display(Name = "Fecha y Hora de Fin", Prompt = "Fecha y Hora de Fin")]
        public string DateFinishTime { get; set; }

        public string Participants { get; set; }
        public List<ParticipantStudentViewModel> ListParticipants { get; set; }
    }

    public class CampaignEditViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Debe rellenar los campos señalados")]
        [Display(Name = "Responsable", Prompt = "Responsable")]
        public string UserId { get; set; }

        [Required(ErrorMessage = "Debe rellenar los campos señalados")]
        [Display(Name = "Tema", Prompt = "Tema")]
        public string Topic { get; set; }

        [Required(ErrorMessage = "Debe rellenar los campos señalados")]
        [Display(Name = "Lugar", Prompt = "Lugar")]
        public string Place { get; set; }

        [Required(ErrorMessage = "Debe rellenar los campos señalados")]
        [Display(Name = "Fecha y Hora de Inicio", Prompt = "Fecha y Hora de Inicio")]
        public string DateInitTime { get; set; }

        [Required(ErrorMessage = "Debe rellenar los campos señalados")]
        [Display(Name = "Fecha y Hora de Fin", Prompt = "Fecha y Hora de Fin")]
        public string DateFinishTime { get; set; }
    }
}
