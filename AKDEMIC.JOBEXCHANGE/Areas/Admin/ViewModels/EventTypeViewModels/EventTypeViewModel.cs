// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.EventTypeViewModels
{
    public class EventTypeViewModel
    {
        public string Name { get; set; }
        public string Color { get; set; }
    }
    
    public class EventTypeEditViewModel: EventTypeViewModel
    {
        public Guid Id { get; set; }
    }
}
