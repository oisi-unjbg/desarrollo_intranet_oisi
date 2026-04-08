// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.ConceptGroupViewModels
{
    public class ConceptGroupViewModel
    {
        public Guid Id { get; set; }
        [Display(Name = "Nombre")]
        public string Name { get; set; }
    }
}
