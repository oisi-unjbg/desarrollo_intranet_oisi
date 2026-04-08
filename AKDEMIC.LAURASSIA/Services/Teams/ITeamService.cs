// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using Microsoft.Graph;

namespace AKDEMIC.LAURASSIA.Services.Teams
{
    public interface ITeamService
    {
        Task<OnlineMeeting> AddMeeting(string email, string password, DateTime start, DateTime end, string subject);
        Task<object> GetMeeting(string email, string password, string meetingId);
        Task DeleteMeeting(string email, string password, string meetingId);
        Task<VirtualClassReport> GetReport(string email, string password, string meetingId);
    }
}
