// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.CAFETERIA.Areas.Student.Models.ServiceTerm
{
    public class ServiceTermViewModel
    {
        public Guid Id { get; set; }
        public string Description { get; set; }
        public int Year { get; set; }
        public string DateBegin { get; set; }
        public string DateEnd { get; set; }
        public bool IsActive { get; set; }
        public int DaysPerWeek { get; set; }
        public int WeeksPerTerm { get; set; }
    }
}
