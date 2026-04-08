// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.LAURASSIA.ViewModels.Report
{
    public class ActivityReportViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public DateTime Date { get; set; }
        public byte UnitIndex { get; set; }
        public string Start { get; set; }
        public string End { get; set; }
        public string Src { get; set; }
        public string Avg { get; set; }
        public decimal? Max { get; set; }
        public decimal? Min { get; set; }
        public int Appr { get; set; }
        public int Nappr { get; set; }
        public int Nr { get; set; }
    }
}
