using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserProcedureReportViewModels
{
    public class ProcedureViewModel
    {
        public Guid Id { get; set; }
        public Guid? FacultyId { get; set; }
        public Guid? ProcedureCategoryId { get; set; }
        public Guid? ProcedureSubcategoryId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Duration { get; set; }

        public FacultyViewModel FacultyViewModel { get; set; }
        public ProcedureCategoryViewModel ProcedureCategoryViewModel { get; set; }
        public ProcedureSubcategoryViewModel ProcedureSubcategoryViewModel { get; set; }
    }
}
