// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.LAURASSIA.ViewModels.Certificate
{
    public class AddEditCertificateViewModel
    {
        public Guid? Id { get; set; }
        public string Name { get; set; }
        public string Course { get; set; }
        public Guid StudentId { get; set; }
        public int Hours { get; set; }
    }
}
