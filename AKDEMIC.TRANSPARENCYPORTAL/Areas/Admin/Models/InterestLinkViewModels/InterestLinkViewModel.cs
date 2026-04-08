// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.InterestLinkViewModels
{
    public class InterestLinkViewModel
    {
        public Guid? Id { get; set; }
        public string Text { get; set; }
        public string Icon { get; set; }
        public string Url { get; set; }
    }
}
