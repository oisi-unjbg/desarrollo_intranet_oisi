// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;

namespace AKDEMIC.ENROLLMENT.ViewModels.JobViewModels.MoodleService
{
    public class UserInfoModel
    {
        public string wstoken { get; set; }
        public string wsfunction { get; set; }
        public Criteria[] criteria { get; set; }
    }

    public class Criteria
    {
        public string key { get; set; }
        public string value { get; set; }
    }

    public class UserInfoResponse
    {
        public List<UserInfoDataResponse> users { get; set; }
    }

    public class UserInfoDataResponse
    {
        public int id { get; set; }
        public string username { get; set; }
        public string firstname { get; set; }
        public string lastname { get; set; }
        public string fullname { get; set; }
        public string email { get; set; }
        public string department { get; set; }
        public int firstaccess { get; set; }
        public int lastaccess { get; set; }
        public string auth { get; set; }
        public bool suspended { get; set; }
        public bool confirmed { get; set; }
        public string lang { get; set; }
        public string theme { get; set; }
        public string timezone { get; set; }
        public int mailformat { get; set; }
        public string description { get; set; }
        public int descriptionformat { get; set; }
        public string country { get; set; }
        public string profileimageurlsmall { get; set; }
        public string profileimageurl { get; set; }
    }
}
