// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.JOBEXCHANGE.Areas.Report.ViewModels.StudentGraduatedSurveyViewModels
{
    public class FacultyViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public List<CareerViewModel> Careers { get; set; }
    }

    public class CareerViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid FacultyId { get; set; }
    }
}
