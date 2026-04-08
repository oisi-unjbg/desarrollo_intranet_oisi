// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.SERVER.Areas.Admin.Models.TopBarModels
{
    public class TopBarLinkModel
    {
        public Guid? Id { get; set; }
        public string Description { get; set; }
        public string Link { get; set; }
    }
}
