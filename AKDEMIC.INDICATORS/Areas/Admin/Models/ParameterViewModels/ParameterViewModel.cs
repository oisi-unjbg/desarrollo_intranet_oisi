using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.INDICATORS.Areas.Admin.Models.ParameterViewModel
{
    public class ParameterViewModel
    {
        public Guid Id { get; set; }

        public string Title { get; set; }

        [Display(Name = "Rango Mínimo", Prompt = "Rango Mínimo")]
        public decimal MindRank { get; set; }

        [Display(Name = "Rango Medio", Prompt = "Rango Medio")]
        public decimal MediumdRank { get; set; }

        [Display(Name = "Rango Máximo", Prompt = "Rango Máximo")]
        public decimal MaxdRank { get; set; }
    }
}
