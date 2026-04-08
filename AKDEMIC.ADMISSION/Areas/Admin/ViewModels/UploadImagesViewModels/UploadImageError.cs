// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.UploadImagesViewModels
{
    public class UploadImageError
    {
        public string FileName { get; set; }
        public string IndexRow { get; set; }
        public string UserName { get; set; } 
        public string Error { get; set; }
    }

    public class UploadImageErrorTemplate
    {
        public List<UploadImageError> ErrorList { get; set; }
        public int UploadRows { get; set; }

    }
}
