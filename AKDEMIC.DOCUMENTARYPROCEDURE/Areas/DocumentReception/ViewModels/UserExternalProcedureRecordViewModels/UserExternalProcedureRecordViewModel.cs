using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.ViewModels.UserExternalProcedureRecordViewModels
{
    public class UserExternalProcedureRecordViewModel
    {
        public Guid Id { get; set; }
        public Guid? DocumentaryRecordTypeId { get; set; }
        public Guid? DocumentTypeId { get; set; }
        public Guid ExternalUserId { get; set; }
        public Guid RecordSubjectTypeId { get; set; }
        public Guid UserExternalProcedureId { get; set; }

        [Required]
        public int Attachments { get; set; } = 0;

        public string UserFullName { get; set; }

        public string UserProcedureName { get; set; }

        public string FullRecordNumber { get; set; }
        public int Type { get; set; }

        [Required]
        public int Pages { get; set; }

        [Required]
        public string Subject { get; set; }

        [Required]
        public string EntryDate { get; set; }

        public string DocumentaryRecordTypeName { get; set; }
        public string DocumentTypeName { get; set; }
        public string RecordSubjectTypeName { get; set; }

        public List<IFormFile> RecordFiles { get; set; }
        public UserExternalProcedureRequestViewModel UserExternalProcedureRequestViewModel { get; set; }
    }
}
