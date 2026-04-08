// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.ConvocationViewModels
{
    public class PostulantViewModel
    {
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Career { get; set; }
        public string Faculty { get; set; }
        public string CreatedAt { get; set; }
        public string AdmittedDate { get; set; }
    }
}
