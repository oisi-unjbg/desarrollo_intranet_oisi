// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.ViewModels.Conference
{
    public class BulkCreateViewModel
    {
        public byte Integration { get; set; }
        public Guid SectionId { get; set; }
        public List<ClassViewModel> List { get; set; }
    }
    public class ClassViewModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid ContentId { get; set; }
        public string Url { get; set; }
        public string Start { get; set; }
        public int? Minutes { get; set; }
        public string GoogleId { get; set; }
        public string Hangout { get; set; }
    }
}
