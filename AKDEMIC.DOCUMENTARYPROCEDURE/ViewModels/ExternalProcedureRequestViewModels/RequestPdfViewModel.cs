// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.ExternalProcedureRequestViewModels
{
    public class RequestPdfVieWModel
    {
        public string FullRecordNumber { get; set; }
        public string ExternalUser { get; set; }
        public string Dependency { get; set; }
        public int Pages { get; set; }
        public string Subject { get; set; }
        public Guid Id { get; set; }
        public Guid UserExternalProcedureId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string QR { get; set; }
    }
}
