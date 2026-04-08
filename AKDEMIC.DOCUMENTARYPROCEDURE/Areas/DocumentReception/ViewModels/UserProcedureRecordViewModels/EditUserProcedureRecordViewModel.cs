using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.ViewModels.UserProcedureRecordViewModels
{
    public class EditUserProcedureRecordViewModel
    {
        public Guid Id { get; set; }

        [Required]
        public int Attachments { get; set; } = 0;

        [Required]
        public int Pages { get; set; }

        [Required]
        public string Subject { get; set; }

        [Required]
        public string EntryDate { get; set; }

        [Required]
        public Guid RecordSubjectTypeId { get; set; }
        public string RecordSubjectTypeName { get; set; }

        public List<RequirementViewModel> ProcedureRequirements { get; set; }
    }
}
