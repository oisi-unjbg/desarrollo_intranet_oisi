using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.UserExternalProcedureViewModels
{
    public class InternalProcedureViewModel
    {
        public Guid Id { get; set; }
        public Guid DependencyId { get; set; }
        public Guid DocumentTypeId { get; set; }
        public Guid? InternalProcedureParentId { get; set; }
        public string UserId { get; set; }

        public string Content { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Duration { get; set; } = 0;
        public bool IsTransparency { get; set; } = false;

        [Required]
        public int Number { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Pages { get; set; }

        [Required]
        public int Priority { get; set; } = 2;

        public int SearchNode { get; set; }
        public int SearchTree { get; set; }

        [Required]
        public string Subject { get; set; }

        public UserExternalProcedureViewModel UserExternalProcedureViewModel { get; set; }

        [NotMapped]
        public Guid UserExternalProcedureId { get; set; }
    }
}
