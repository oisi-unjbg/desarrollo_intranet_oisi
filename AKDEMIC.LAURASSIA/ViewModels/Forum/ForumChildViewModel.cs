// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.ViewModels.Forum
{
    public class ForumChildViewModel
    {
        public string Message { get; set; }
        public Guid ForumId { get; set; }
        public Guid? ParentId { get; set; }
        public List<ForumFilesViewModel> Files { get; set; }
    }
}
