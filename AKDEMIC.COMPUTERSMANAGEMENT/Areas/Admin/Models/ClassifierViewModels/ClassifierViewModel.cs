// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.ComponentModel.DataAnnotations;
using System;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Models.ClassifierViewModels
{
    public class ClassifierViewModel
    {
        public Guid Id { get; set; }
        public Guid ParentId { get; set; }

        [MaxLength(50)]
        public string Code { get; set; }

        public string Name { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }
    }
}
