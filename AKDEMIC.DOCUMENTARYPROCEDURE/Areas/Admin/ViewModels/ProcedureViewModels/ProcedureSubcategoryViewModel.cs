using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.ProcedureViewModels
{
    public class ProcedureSubcategoryViewModel
    {
        public Guid Id { get; set; }
        public Guid ProcedureCategoryId { get; set; }

        [Required]
        public string Name { get; set; }

        public ProcedureCategory ProcedureCategory { get; set; }
    }
}
