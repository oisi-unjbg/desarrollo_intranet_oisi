// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;

namespace AKDEMIC.PREUNIVERSITARY.ViewModels
{
    public class HighChartModel
    {
        public List<string> Labels { get; set; } = new List<string>();
        public List<DatasetModel> Datasets { get; set; } = new List<DatasetModel>();
    }

    public class DatasetModel
    {
        public string Name { get; set; }
        public List<int> Data { get; set; } = new List<int>();
    }

    //public class DatasetHighChartPie
    //{
    //    public string Name { get; set; }
    //    public decimal Y { get; set; }
    //}
}
