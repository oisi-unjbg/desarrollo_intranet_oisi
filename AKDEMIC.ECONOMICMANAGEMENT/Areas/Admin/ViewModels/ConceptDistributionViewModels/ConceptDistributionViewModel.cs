using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.ConceptDistributionViewModels
{
    public class ConceptDistributionViewModel
    {
        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Nombre")]
        public string Name { get; set; }

        public int FirstWeight { get; set; }

        public List<ConceptDistributionDependencyViewModel> Distributions { get; set; }
    }

    public class ConceptDistributionDependencyViewModel
    {
        [Required(ErrorMessage = "Debe Seleccionar una Dependencia")]
        public Guid DependencyId { get; set; }

        public int Weight { get; set; }
    }

    public class EditConceptDistributionViewModel: ConceptDistributionViewModel
    {
        public Guid Id { get; set; }
    }
}
