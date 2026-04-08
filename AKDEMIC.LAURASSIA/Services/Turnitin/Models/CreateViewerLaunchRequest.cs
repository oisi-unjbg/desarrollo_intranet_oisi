// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.LAURASSIA.Services.Turnitin.Models
{
    public class CreateViewerLaunchRequest
    {
        public string viewer_user_id { get; set; }
        public string locale { get; set; }
        public string viewer_default_permission_set { get; set; }
        public ViewerPermissions viewer_permissions { get; set; }
        public Similarity similarity { get; set; }
        public AuthorMetadataOverride author_metadata_override { get; set; }
        //public Eula eula { get; set; }
        public Sidebar sidebar { get; set; }
    }
    public class AuthorMetadataOverride
    {
        public string family_name { get; set; }
        public string given_name { get; set; }
    }

    //public class Eula
    //{
    //    public string version { get; set; }
    //    public DateTime accepted_timestamp { get; set; }
    //    public string language { get; set; }
    //}

    public class Modes
    {
        public bool match_overview { get; set; }
        public bool all_sources { get; set; }
    }
    public class Sidebar
    {
        public string default_mode { get; set; }
    }

    public class Similarity
    {
        public string default_mode { get; set; }
        public Modes modes { get; set; }
        public ViewSettings view_settings { get; set; }
    }

    public class ViewerPermissions
    {
        public bool may_view_submission_full_source { get; set; }
        public bool may_view_match_submission_info { get; set; }
        public bool may_view_document_details_panel { get; set; }
    }
}
