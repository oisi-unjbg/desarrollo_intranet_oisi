// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.External.ViewModels.UserProcedureHistoryViewModels
{
    public class UserProcedureViewModel
    {
        public Guid Id { get; set; }
        public string CreatedFormattedDate { get; set; }
        public Guid ProcedureId { get; set; }
        public string ProcedureName { get; set; }
        public decimal? Cost { get; set; }
        public int ProcedureDuration { get; set; }
        public int Status { get; set; }
        public string Comment { get; set; }
        public string UrlImage { get; set; }
        public PaymentViewModel Payment { get; set; }
    }
}
