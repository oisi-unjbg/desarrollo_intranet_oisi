// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.UploadGraduatesViewModels
{
    public class UploadGraduateErrors
    {
        public string IndexRow { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string CareerName { get; set; }
        public string Error { get; set; }
    }

    public class UploadGraduateErrorTemplate
    {
        public List<UploadGraduateErrors> ErrorList { get; set; }
        public int UploadRows { get; set; }

    }
}
