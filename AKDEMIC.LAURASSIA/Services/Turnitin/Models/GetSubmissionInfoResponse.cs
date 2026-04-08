// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.Services.Turnitin.Models
{
    public class GetSubmissionInfoResponse
    {
        public string id { get; set; }
        public string owner { get; set; }
        public string title { get; set; }
        public string status { get; set; }
        public string content_type { get; set; }
        public int page_count { get; set; }
        public int word_count { get; set; }
        public int character_count { get; set; }
        public string error_code { get; set; }
        public DateTime created_time { get; set; }
        public List<string> capabilities { get; set; }
    }
}
