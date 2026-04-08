// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using AKDEMIC.TEACHINGMANAGEMENT.Services.WebEx.Models;

namespace AKDEMIC.TEACHINGMANAGEMENT.Services.WebEx
{
    public interface IWebExService
    {
        Task<VirtualClassReport> GetAttendeeHistory(WebExCredential config, string id);
    }
}
