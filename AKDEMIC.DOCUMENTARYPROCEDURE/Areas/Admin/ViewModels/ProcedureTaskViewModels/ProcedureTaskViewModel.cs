// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.ProcedureTaskViewModels
{
    public class ProcedureTaskViewModel
    {
        public Guid? Id { get; set; }
        public string Description { get; set; }
        public Guid ProcedureId { get; set; }
        public byte? Type { get; set; }
        public byte? RecordHistoryType { get; set; }
        public byte? ActivityType { get; set; }
    }
}
