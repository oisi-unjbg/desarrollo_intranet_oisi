// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.LanguageViewModels
{
    public class LanguageViewModel
    {
        public string Name { get; set; }
    }

    public class LanguageEditViewModel : LanguageViewModel
    {
        public Guid Id { get; set; }
    }
}
