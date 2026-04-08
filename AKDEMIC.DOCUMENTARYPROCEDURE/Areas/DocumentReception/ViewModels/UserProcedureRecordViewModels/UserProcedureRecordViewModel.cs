using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.ViewModels.UserProcedureRecordViewModels
{
    public class UserProcedureRecordViewModel
    {
        public Guid Id { get; set; }
        public Guid? DocumentaryRecordTypeId { get; set; }
        public Guid? DocumentTypeId { get; set; }
        public Guid RecordSubjectTypeId { get; set; }
        public string UserId { get; set; }
        public Guid UserProcedureId { get; set; }

        [Required]
        public int Attachments { get; set; } = 0;

        public string UserFullName { get; set; }

        public string UserProcedureName { get; set; }

        public string FullRecordNumber { get; set; }

        //[Required]
        //public int RecordNumber { get; set; }

        [Required]
        public int Pages { get; set; }

        [Required]
        public string Subject { get; set; }

        [Required]
        public string EntryDate { get; set; }

        //[DataType(DataType.Upload, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        //[Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.FILE_EXTENSIONS)]
        //[Display(Name = "ResolutionDocument", Prompt = "ResolutionDocument")]

        public string DocumentaryRecordTypeName { get; set; }
        public string DocumentTypeName { get; set; }
        public string RecordSubjectTypeName { get; set; }

        //public List<ProcedureRequirement> ProcedureRequirements { get; set; }
        public List<RequirementViewModel> Requirements { get; set; }
        public List<IFormFile> RecordFiles { get; set; }
    }
}
