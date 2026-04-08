using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Overrides;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.ViewModels.UserExternalProcedureRecordViewModels;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.InternalProcedureViewModels
{
    public class UserProcedureViewModel
    {
        public Guid Id { get; set; }
        public Guid DependencyVId { get; set; }
        public Guid DependencyInternalId { get; set; }
        public Guid DocumentTypeId { get; set; }
        public Guid UserExternalProcedureId { get; set; }
        public string UserId { get; set; }

        public Guid InternalProcedureParentId { get; set; }

        public string Content { get; set; }
        public int PriorityInternal { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Duration { get; set; } = 0;
        public Guid ExternalPriority { get; set; }
        [Required]
        public int Pages { get; set; }
        [Required]
        public string Subject { get; set; }
        public int Type { get; set; }
        [NotMapped]
        public string Code { get; set; }
        [Required]
        public string EntryDate { get; set; }
        [DataType(DataType.Upload)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.PDF_IMG_DOCUMENTS)]
        public List<IFormFile> DocumentFiles { get; set; }
        [Required]
        public int ProcedureType { get; set; }
        public Guid ExternalUserId { get; set; }
        public Guid ExternalProcedureId { get; set; }
        public InternalProcedureViewModel InternalProcedureViewModel { get; set; }
        public UserExternalProcedureRequestViewModel UserExternalProcedureRequestViewModel { get; set; }
        public UserInternalProcedureViewModel UserInternalProcedureViewModel { get; set; }
        public IEnumerable<InternalProcedureFileViewModel> DeleteInternalProcedureFileViewModels { get; set; }
        public IEnumerable<InternalProcedureReferenceViewModel> CreateInternalProcedureReferenceViewModels { get; set; }
        public IEnumerable<InternalProcedureReferenceViewModel> DeleteInternalProcedureReferenceViewModels { get; set; }
        public IEnumerable<UserInternalProcedureViewModel> UserInternalProcedureViewModels { get; set; }
        public List<Guid> SignedDocuments { get; set; }
    }
}
