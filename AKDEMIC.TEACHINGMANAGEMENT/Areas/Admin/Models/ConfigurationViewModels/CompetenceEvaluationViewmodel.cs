// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.ConfigurationViewModels
{
    public class CompetenceEvaluationViewmodel
    {
        public Guid Id { get; set; }
        public Guid EvaluationTypeId { get; set; }
        public string EvaluationType { get; set; }
        public string Name { get; set; }
        public int Percentage { get; set; }
    }
}
