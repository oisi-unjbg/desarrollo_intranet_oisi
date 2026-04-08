// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.LAURASSIA.ViewModels.Qualification
{
    public class PublishGradeViewModel
    {
        public string Title { get; set; }
        public int Percentaje { get; set; }
    }
    public class PrevisualizationDataViewModel
    {
        public Guid ActivityId { get; set; }
        public int Type { get; set; }
        public decimal Percent { get; set; }
        public string Name { get; set; }
        public string Date { get; set; }
    }

    public class PublishGradeDataViewModel
    {
        public Guid StudentSectionId { get; set; }
        public decimal Score { get; set; }
    }

    public class DataViewPrevisualization
    {
        public string UserId { get; set; }
        public Guid StudentSectionId { get; set; }
        public string FullName { get; set; }
        public decimal Score { get; set; }
        public bool QualificationMode { get; set; }
        public string AcumulativeScore { get; set; }
    }
}
