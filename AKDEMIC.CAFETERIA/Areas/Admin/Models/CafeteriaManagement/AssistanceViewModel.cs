// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Office2010.ExcelAc;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Models.CafeteriaManagement
{
    public class AssistanceViewModel
    {
        public Guid WeekId{ get; set; }
        public List<AssistanceStudentViewModel> Students { get; set; }
    }

    public class AssistanceStudentViewModel
    {
        public Guid Id { get; set; }
        public bool Attendance { get; set; }
    }
}
