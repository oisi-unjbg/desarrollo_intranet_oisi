using AKDEMIC.CORE.Overrides;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.InternalProcedureViewModels
{
    public class InternalProcedureViewModel
    {
        public Guid Id { get; set; }
        public Guid DependencyId { get; set; }
        public Guid DocumentTypeId { get; set; }
        public Guid? InternalProcedureParentId { get; set; }
        public string UserId { get; set; }

        public string Content { get; set; }
        public int AnswerType { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Duration { get; set; } = 0;
        public bool IsTransparency { get; set; } = false;

        [Required]
        public int Number { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Pages { get; set; }

        [Required]
        public int Priority { get; set; } = 2;

        public int SearchNode { get; set; }
        public int SearchTree { get; set; }

        public string Subject { get; set; }

        [NotMapped]
        public string Code { get; set; }



        public UserExternalProcedureViewModel UserExternalProcedureViewModel { get; set; }
        public UserInternalProcedureViewModel UserInternalProcedureViewModel { get; set; }

        public Guid UserInternalProcedureId { get; set; }
        public Guid UserExternalProcedureId { get; set; }

        public IEnumerable<InternalProcedureFileViewModel> DeleteInternalProcedureFileViewModels { get; set; }
        public IEnumerable<InternalProcedureReferenceViewModel> CreateInternalProcedureReferenceViewModels { get; set; }
        public IEnumerable<InternalProcedureReferenceViewModel> DeleteInternalProcedureReferenceViewModels { get; set; }

        public IEnumerable<UserInternalProcedureViewModel> UserInternalProcedureViewModels { get; set; }

        [DataType(DataType.Upload)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.DOCUMENTS)]
        public List<IFormFile> DocumentFiles { get; set; }

        public List<Guid> SignedDocuments { get; set; }

    }
}
