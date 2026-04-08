using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ESCALAFON.Areas.Education.ViewModels.WorkerTraining
{
    public class WorkerTrainingViewModel
    {
        public string FullName { get; set; }

        [Display(Name = "Total Horas", Prompt = "Total Horas")]
        public decimal TotalHours { get; set; }
        [Display(Name = "Total Creditos", Prompt = "Total Creditos")]
        public decimal Credits { get; set; }
        [Display(Name = "Tipo", Prompt = "Tipo")]
        public byte Type { get; set; }
        [Display(Name = "Fec. Inicio", Prompt = "Fec. Inicio")]
        [Required]
        public string StartDate { get; set; }
        [Display(Name = "Fec. Fin", Prompt = "Fec. Fin")]
        [Required]
        public string EndDate { get; set; }
        [Display(Name = "Institución", Prompt = "Institución")]
        public string Institution { get; set; }
        public int? WorkerStudyModality { get; set; } //AKDEMIC.CORE.Helpers.ConstantHelpers.SCALE_WORKER_STUDY_MODALITY
        public string WorkerStudyModalityText { get; set; }

        [Display(Name = "Número de Registro", Prompt = "Número de Registro")]
        public string RegisterNumber { get; set; }
        public string UserId { get; set; }
        public IFormFile TrainingDocument { get; set; }
        public string TrainingDocumentUrl { get; set; }
        public Guid? WorkerTrainingId { get; set; }
    }
}
