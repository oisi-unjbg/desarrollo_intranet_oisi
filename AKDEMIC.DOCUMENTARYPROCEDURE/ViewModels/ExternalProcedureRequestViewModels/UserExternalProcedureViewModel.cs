// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.ExternalProcedureRequestViewModels
{
    public class UserExternalProcedureViewModel
    {
        public Guid ExternalProcedureId { get; set; }

        public Guid RecordSubjectTypeId { get; set; }
        public int Pages { get; set; }
        public string Subject { get; set; }
        public Guid DocumentTypeId { get; set; }

        public List<FileViewModel> Files { get; set; }

        public ExternalUserViewModel ExternalUser { get; set; }
    }
}
