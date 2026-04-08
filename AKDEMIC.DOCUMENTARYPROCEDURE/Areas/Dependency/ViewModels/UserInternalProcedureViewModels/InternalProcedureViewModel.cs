using AKDEMIC.CORE.Overrides;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.UserInternalProcedureViewModels
{
    public class InternalProcedureViewModel
    {
        public Guid Id { get; set; }
        public Guid DependencyId { get; set; }
        public Guid DocumentTypeId { get; set; }
        public Guid? InternalProcedureParentId { get; set; }
        public Guid? UserExternalProcedure { get; set; }
        public string UserId { get; set; }

        public string Content { get; set; }
        public int AnswerType { get; set; }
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




        [Required]
        public int ProcedureType { get; set; }
        public Guid ExternalUserId { get; set; }
        public Guid ExternalProcedureId { get; set; }




        public UserInternalProcedureViewModel UserInternalProcedureViewModel { get; set; }

        [NotMapped]
        public Guid UserInternalProcedureId { get; set; }

        public IEnumerable<InternalProcedureReferenceViewModel> InternalProcedureReferenceViewModels { get; set; }
        public IEnumerable<UserInternalProcedureViewModel> UserInternalProcedureViewModels { get; set; }

        public int Count { get; set; }

        [DataType(DataType.Upload)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.DOCUMENTS)]
        public IEnumerable<IFormFile> DocumentFiles { get; set; }
    }
}
