using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.UserProcedureViewModels
{
    public class UserProcedureDerivationViewModel
    {
        public Guid Id { get; set; }
        public Guid DependencyId { get; set; }
        public Guid DependencyFromId { get; set; }
        public Guid ActivityProcedureId { get; set; }
        public string UserDependencyId { get; set; }
        public Guid UserProcedureId { get; set; }

        public string Observation { get; set; }
        public int Status { get; set; }
        public UserProcedureViewModel UserProcedureViewModel { get; set; }

        [DataType(DataType.Upload)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.DOCUMENTS)]
        public IEnumerable<IFormFile> DocumentFiles { get; set; }

        public IFormFile FinalDocumentTask { get; set; }

        public Guid? RecordHistoryTaskId { get; set; }
    }
}
