using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserInternalProcedureDependencyReportViewModels.PdfViewModels
{
    public class UserInternalProcedureViewModel
    {
        public Guid Id { get; set; }
        public Guid DependencyId { get; set; }
        public Guid InternalProcedureId { get; set; }
        public string UserId { get; set; }

        public string Observation { get; set; }

        [Required]
        public int Status { get; set; } = 1;

        public string ParsedCreatedAt { get; set; }
        public string ParsedUpdatedAt { get; set; }
        public string ParsedFinishAt { get; set; }

        public DependencyViewModel DependencyViewModel { get; set; }
        public InternalProcedureViewModel InternalProcedureViewModel { get; set; }
        public UserViewModel UserViewModel { get; set; }
    }
}
