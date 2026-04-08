using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.UserExternalProcedureViewModels
{
    public class UserExternalProcedureRecordViewModel
    {
        public Guid Id { get; set; }
        public Guid DocumentaryRecordTypeId { get; set; }
        public Guid? DocumentTypeId { get; set; }
        public Guid RecordSubjectTypeId { get; set; }
        public Guid UserExternalProcedureId { get; set; }

        [Required]
        public DateTime EntryDate { get; set; }
        public string EntryDateString { get; set; }

        [Required]
        public string FullRecordNumber { get; set; }

        [Required]
        public int Pages { get; set; }

        [Required]
        public int RecordNumber { get; set; }

        [Required]
        public string Subject { get; set; }
    }
}
