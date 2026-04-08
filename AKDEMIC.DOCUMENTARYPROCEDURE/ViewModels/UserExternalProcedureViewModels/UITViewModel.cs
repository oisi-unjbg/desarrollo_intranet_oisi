using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.UserExternalProcedureViewModels
{
    public class UITViewModel
    {
        public Guid Id { get; set; }

        [Required]
        public decimal Value { get; set; }

        [Required]
        public int Year { get; set; }
    }
}
