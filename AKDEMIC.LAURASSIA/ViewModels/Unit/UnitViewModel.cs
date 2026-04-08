// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using AKDEMIC.ENTITIES.Models.Laurassia;

namespace AKDEMIC.LAURASSIA.ViewModels.Unit
{
    public class UnitViewModel
    {
        public UnitViewModel()
        {
            VExams = new List<VExam>();
            LstUnits = null;
        }
        public Guid UnitId { get; set; }

        public String Name { get; set; }

        public Int32 Level { get; set; }

        public String Url { get; set; }

        public String Hyperlink { get; set; }

        public string Type { get; set; }

        public string Class { get; set; }

        public bool Current { get; set; }

        public virtual List<VExam> VExams { get; set; }

        public List<UnitViewModel> LstUnits { get; set; }

        public List<UnitViewModel> instance;
    }
}
