// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.Services.Turnitin.Models
{
    public class CreateSubmissionRequest
    {
        public string owner { get; set; }
        public string title { get; set; }
        public string submitter { get; set; }
        public string owner_default_permission_set { get; set; }
        public string submitter_default_permission_set { get; set; }
        public bool extract_text_only { get; set; }
        public Metadata metadata { get; set; }
    }

    public class Group
    {
        public string id { get; set; }
        public string name { get; set; }
        public string type { get; set; }
    }

    public class GroupContext
    {
        public string id { get; set; }
        public string name { get; set; }
        public List<Owner> owners { get; set; }
    }

    public class Metadata
    {
        public List<Owner> owners { get; set; }
        public Submitter submitter { get; set; }
        public Group group { get; set; }
        public GroupContext group_context { get; set; }
        public DateTime original_submitted_time { get; set; }
        public string custom { get; set; }
    }

    public class Owner
    {
        public string id { get; set; }
        public string given_name { get; set; }
        public string family_name { get; set; }
        public string email { get; set; }
    }

    public class Submitter
    {
        public string id { get; set; }
        public string given_name { get; set; }
        public string family_name { get; set; }
        public string email { get; set; }
    }
}
