// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.Services.Turnitin.Models
{
    public class GenerateSimilarityReportRequest
    {
        public IndexingSettings indexing_settings { get; set; }
        public GenerationSettings generation_settings { get; set; }
        public ViewSettings view_settings { get; set; }
    }
    public class GenerationSettings
    {
        public List<string> search_repositories { get; set; }
        public List<string> submission_auto_excludes { get; set; }
        public string auto_exclude_self_matching_scope { get; set; }
        public string priority { get; set; }
    }

    public class IndexingSettings
    {
        public bool add_to_index { get; set; }
    }

    public class ViewSettings
    {
        public bool exclude_quotes { get; set; }
        public bool exclude_bibliography { get; set; }
        public bool exclude_citations { get; set; }
        public bool exclude_abstract { get; set; }
        public bool exclude_methods { get; set; }
        public bool exclude_custom_sections { get; set; }
        public bool exclude_preprints { get; set; }
        public int exclude_small_matches { get; set; }
        public bool exclude_internet { get; set; }
        public bool exclude_publications { get; set; }
        public bool exclude_crossref { get; set; }
        public bool exclude_crossref_posted_content { get; set; }
        public bool exclude_submitted_works { get; set; }
    }
}
