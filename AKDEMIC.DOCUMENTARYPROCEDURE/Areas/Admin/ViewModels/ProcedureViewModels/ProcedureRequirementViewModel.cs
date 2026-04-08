using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.ProcedureViewModels
{
    public class ProcedureRequirementViewModel
    {
        public Guid Id { get; set; }
        public Guid ProcedureId { get; set; }

        [Required]
        public string Name { get; set; }
        public string Code { get; set; }
        public decimal Cost { get; set; }
        public byte Type { get; set; }
        public byte? SystemValidationType { get; set; }

        public ProcedureViewModel ProcedureViewModel { get; set; }
    }
}
