// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.LAURASSIA.Services.Turnitin.Models
{
    public class GetSimilarityReportInfoResponse
    {
        public string submission_id { get; set; }
        public int? overall_match_percentage { get; set; }
        public int? internet_match_percentage { get; set; }
        public int? publication_match_percentage { get; set; }
        public int? submitted_works_match_percentage { get; set; }
        public string status { get; set; }
        public DateTime time_requested { get; set; }
        public DateTime time_generated { get; set; }
        public int? top_source_largest_matched_word_count { get; set; }
    }
}
