using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserInternalProcedureDependencyReportViewModels.PdfViewModels
{
    public class InternalProcedureViewModel
    {
        public Guid Id { get; set; }

        public string Content { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Duration { get; set; } = 0;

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

        [NotMapped]
        public string Code { get; set; }

        public string ParsedCreatedAt { get; set; }
        public string ParsedUpdatedAt { get; set; }
        public string ParsedFinishAt { get; set; }

    }
}
