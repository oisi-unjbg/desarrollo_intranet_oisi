// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.LAURASSIA.Services.Turnitin.Models
{
    public class CreateSubmissionResponse
    {
        public Guid? id { get; set; }
        public string owner { get; set; }
        public string title { get; set; }
        public string status { get; set; }
        public DateTime created_time { get; set; }
    }
}
