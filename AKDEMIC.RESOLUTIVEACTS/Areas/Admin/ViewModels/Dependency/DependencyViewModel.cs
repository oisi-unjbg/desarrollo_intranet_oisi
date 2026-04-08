// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.RESOLUTIVEACTS.Areas.Admin.ViewModels.Dependency
{
    public class DependencyViewModel
    {
        public Guid Id { get; set; }
        public string LegalSecretaryId { get; set; }
        public string LegalSecretaryFullName { get; set; }
        public string ResolutiveActsDirectorId { get; set; }
        public string ResolutiveActsDirectorFullName { get; set; }
        public string ResolutiveActsValidatorId { get; set; }
        public string ResolutiveActsFullName { get; set; }
    }
}
