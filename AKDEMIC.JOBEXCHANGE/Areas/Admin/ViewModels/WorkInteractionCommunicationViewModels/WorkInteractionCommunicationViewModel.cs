// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.WorkInteractionCommunicationViewModels
{
    public class WorkInteractionCommunicationViewModel
    {
        public string CreationDate { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string Link { get; set; }

        public Guid CareerId { get; set; }
    }

    public class WorkInteractionCommunicationEditViewModel : WorkInteractionCommunicationViewModel
    {
        public Guid Id { get; set; }
    }
}
