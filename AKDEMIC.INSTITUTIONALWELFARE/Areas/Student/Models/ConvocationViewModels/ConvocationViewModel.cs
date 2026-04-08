// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Student.Models.ConvocationViewModels
{
    public class ConvocationViewModel
    {
        public Guid Id { get; set; }
        public byte Type { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string PostulationStartDate { get; set; }
        public string PostulationEndDate { get; set; }

        public string PostulationDate { get; set; }
        public byte? PostulationStatus { get; set; }

        public List<RequirementViewModel> Requirements { get; set; }
        public List<FormatViewModel> Formats { get; set; }
    }
}
