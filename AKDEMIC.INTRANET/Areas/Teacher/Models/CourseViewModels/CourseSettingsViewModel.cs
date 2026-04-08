// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Office2010.ExcelAc;

namespace AKDEMIC.INTRANET.Areas.Teacher.Models.CourseViewModels
{
    public class CourseSettingsViewModel
    {
        public Guid CourseId { get; set; }
        public Guid TermId { get; set; }
        public string CourseFullName { get; set; }
        public string TermName { get; set; }
        public decimal TheoricalHours { get; set; }
        public decimal VirtualHours { get; set; }
        public decimal PracticalHours { get; set; }
        public decimal SeminarHours { get; set; }
        public decimal TotalHours => TheoricalHours + VirtualHours + PracticalHours + SeminarHours;
        public string Coordinator { get; set; }
        public Guid CourseComponentId { get; set; }
        public bool CanEdit { get; set; }
        public List<CourseUnitViewModel> CourseUnits { get; set; }
    }
}
