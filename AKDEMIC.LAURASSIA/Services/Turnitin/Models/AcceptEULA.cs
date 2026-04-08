// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.LAURASSIA.Services.Turnitin.Models
{
    public class AcceptEULA
    {
        public DateTime accepted_timestamp { get; set; }
        public string version { get; set; }
        public string user_id { get; set; }
        public string language { get; set; }
    }
}
