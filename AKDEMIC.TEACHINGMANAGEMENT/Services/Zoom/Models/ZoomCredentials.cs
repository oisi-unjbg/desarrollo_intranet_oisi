// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Services.Zoom.Models
{
    public class ZoomCredentials
    {
        public List<ZoomCredential> Configs { get; set; }
    }

    public class ZoomCredential
    {
        public string Institution { get; set; }
        public string AccountId { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
    }
}
