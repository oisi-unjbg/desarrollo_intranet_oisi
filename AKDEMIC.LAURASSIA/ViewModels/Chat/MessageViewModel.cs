// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.LAURASSIA.ViewModels.Chat
{

    public class MessageViewModel
    {
        public string Message { get; set; }
        public string EmisorId { get; set; }
        public string ReceptorId { get; set; }
        public Guid SectionId { get; set; }
        public Guid ChatId { get; set; }
    }
}
