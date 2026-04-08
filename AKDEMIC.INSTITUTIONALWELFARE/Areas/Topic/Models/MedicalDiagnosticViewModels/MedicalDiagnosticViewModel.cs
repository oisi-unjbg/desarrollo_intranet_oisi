using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Topic.Models.MedicalDiagnosticViewModels
{
    public class MedicalDiagnosticViewModel
    {
        public Guid Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Code { get; set; }
        public string Description { get; set; }
    }
}
