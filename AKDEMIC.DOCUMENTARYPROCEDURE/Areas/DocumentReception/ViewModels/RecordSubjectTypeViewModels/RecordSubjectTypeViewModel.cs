using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.ViewModels.RecordSubjectTypeViewModels
{
    public class RecordSubjectTypeViewModel
    {
        public Guid Id { get; set; }

        [Required]
        public string Code { get; set; }

        [Required]
        public string Name { get; set; }
    }
}
