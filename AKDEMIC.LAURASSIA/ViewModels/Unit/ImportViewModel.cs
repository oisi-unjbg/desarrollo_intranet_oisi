// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.ViewModels.Unit
{
    public class ImportResourcesViewModel
    {
        public List<ImportActivityViewModel> Resources { get; set; }
        public Guid ContentId { get; set; }
    }

    public class ImportActivityViewModel
    {
        public Guid Id { get; set; }
        public string Activity { get; set; }
    }
}
