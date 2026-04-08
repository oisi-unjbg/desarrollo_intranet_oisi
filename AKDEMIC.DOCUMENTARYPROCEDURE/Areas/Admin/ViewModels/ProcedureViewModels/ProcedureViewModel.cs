using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.ProcedureViewModels
{
    public class ProcedureViewModel
    {
        public Guid Id { get; set; }
        public Guid? ClassifierId { get; set; }
        public Guid? DependencyId { get; set; }
        public string Dependency { get; set; }
        public Guid? ConceptId { get; set; }
        public Guid? ProcedureCategoryId { get; set; }
        public Guid? ProcedureSubcategoryId { get; set; }
        public Guid? StartDependencyId { get; set; }

        public string EnabledStartDate { get; set; }
        public string EnabledEndDate { get; set; }

        public string Description { get; set; }

        public bool Enabled { get; set; }

        public byte Type { get; set; }
        public byte? MaximumRequestByTerm { get; set; }

        public bool EnableTupa { get; set; }
        public bool TupaReadonly { get; set; }

        [Required]
        public string Name { get; set; }
        public string Code { get; set; }
        public bool HasPicture { get; set; }
        public bool HasConcept { get; set; }
        [Required]
        [Range(0, int.MaxValue)]
        public int Duration { get; set; }

        [Required]
        public int Score { get; set; }
        public string Accounting { get; set; }
        public string LegalBase { get; set; }
        public ConceptViewModel ConceptViewModel { get; set; }
        public ClassifierViewModel ClassifierViewModel { get; set; }
        public FacultyViewModel FacultyViewModel { get; set; }
        public ProcedureCategoryViewModel ProcedureCategoryViewModel { get; set; }
        public ProcedureSubcategoryViewModel ProcedureSubcategoryViewModel { get; set; }
        public UITViewModel UITViewModel { get; set; }

        public Dictionary<string, string> ProcedureScores { get; set; }
        public Dictionary<string, string> ProcedureResolutionResolutionTypes { get; set; }
    }
}
