using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.PerformanceEvaluationTemplateViewModel
{
    public class PerformanceEvaluationTemplateViewModel
    {
        public Guid? Id { get; set; }
        [Display(Name = "Nombre", Prompt = "Ingresar nombre")]
        public string Name { get; set; }
        [Display(Name = "Calificación", Prompt = "Valor máximo")]
        public byte Max { get; set; }
        [Display(Name = "Rol", Prompt = "Seleccione rol")]
        public string RoleId { get; set; }
        [Display(Name = "Objetivo", Prompt = "Ingresar objetivo")]
        public string Target { get; set; }
        [Display(Name = "Instrucciones", Prompt = "Ingresar Instrucciones")]
        public string Instructions { get; set; }
        public bool EnabledCriterions { get; set; }
    }
}
