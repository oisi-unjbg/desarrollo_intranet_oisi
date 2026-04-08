using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.ExternalProcedureViewModels
{
    public class ExternalProcedureViewModel
    {
        public Guid Id { get; set; }
        public Guid? ClassifierId { get; set; }
        public Guid DependencyId { get; set; }
        public Guid? ConceptId { get; set; }
        public string Code { get; set; }
        public string Comment { get; set; }
        public bool HasConcept { get; set; }

        [Required]
        public decimal Cost { get; set; }
        public bool IsTransparency { get; set; } = false;

        [Required]
        public string Name { get; set; }
        public int? StaticType { get; set; }

        public UITViewModel UITViewModel { get; set; }
    }
}
