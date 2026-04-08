// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using Azure.Identity;
using Microsoft.Graph;

namespace AKDEMIC.LAURASSIA.Services.Teams
{
    public class TeamService : ITeamService
    {
        private readonly string[] _scopes = { "User.Read" };
        private readonly string _clientId = "82fda1e5-55ee-4666-96df-fd7371103ee8";
        private readonly string _tenantId = "57c17caf-c500-4ffc-9976-f85fc6c66d47";

        /// <summary>
        /// apps
        /// https://portal.azure.com/#view/Microsoft_AAD_RegisteredApps/ApplicationsListBlade
        /// 
        /// doc
        /// https://docs.microsoft.com/en-us/graph/api/application-post-onlinemeetings?view=graph-rest-1.0&tabs=csharp
        /// 
        /// rdamian@uncp.edu.pe
        /// Rr22@Fzcn
        /// 
        /// </summary>
        /// <returns></returns>
        /// 

        public async Task<OnlineMeeting> AddMeeting(string email, string password, DateTime start, DateTime end, string subject)
        {
            try
            {
                var options = new TokenCredentialOptions
                {
                    AuthorityHost = AzureAuthorityHosts.AzurePublicCloud
                };

                var credential = new UsernamePasswordCredential(email, password, _tenantId, _clientId, options);
                var service = new GraphServiceClient(credential, _scopes);

                var onlineMeeting = new OnlineMeeting
                {
                    StartDateTime = start,
                    EndDateTime = end,
                    Subject = subject,
                    RecordAutomatically = true,
                    AllowAttendeeToEnableCamera = true,
                    AllowAttendeeToEnableMic = true,
                    AllowTeamworkReactions = true
                };

                var result = await service.Me.OnlineMeetings.Request().AddAsync(onlineMeeting);

                return result;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<object> GetMeeting(string email, string password, string meetingId)
        {
            try
            {
                var options = new TokenCredentialOptions
                {
                    AuthorityHost = AzureAuthorityHosts.AzurePublicCloud
                };

                var credential = new UsernamePasswordCredential(email, password, _tenantId, _clientId, options);
                var service = new GraphServiceClient(credential, _scopes);

                var result = await service.Me.OnlineMeetings[meetingId].Request().GetAsync();
                return result;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task DeleteMeeting(string email, string password, string meetingId)
        {
            try
            {
                var options = new TokenCredentialOptions
                {
                    AuthorityHost = AzureAuthorityHosts.AzurePublicCloud
                };

                var credential = new UsernamePasswordCredential(email, password, _tenantId, _clientId, options);
                var service = new GraphServiceClient(credential, _scopes);

                await service.Me.OnlineMeetings[meetingId].Request().DeleteAsync();
            }
            catch (Exception)
            {
                return;
            }
        }

        public async Task<VirtualClassReport> GetReport(string email, string password, string meetingId)
        {
            try
            {
                var options = new TokenCredentialOptions
                {
                    AuthorityHost = AzureAuthorityHosts.AzurePublicCloud
                };

                var credential = new UsernamePasswordCredential(email, password, _tenantId, _clientId, options);
                var service = new GraphServiceClient(credential, _scopes);

                var result = await service.Me.OnlineMeetings[meetingId].AttendanceReports.Request().GetAsync();

                var report = new VirtualClassReport();

                var participants = new List<User>();

                var vc = result.FirstOrDefault();
                if (vc != null)
                {
                    report.Start = vc.MeetingStartDateTime.Value.DateTime.ToDefaultTimeZone();
                    report.End = vc.MeetingEndDateTime.Value.DateTime.ToDefaultTimeZone();
                    report.Duration = report.End.Subtract(report.Start);

                    var result2 = await service.Me.OnlineMeetings[meetingId].AttendanceReports[vc.Id].Request().Expand("attendanceRecords").GetAsync();

                    for (var i = 0; i < result2.AttendanceRecords.Count; i++)
                    {
                        for (var j = 0; j < result2.AttendanceRecords[i].AttendanceIntervals.Count(); j++)
                        {
                            var join = result2.AttendanceRecords[i].AttendanceIntervals.ElementAt(j).JoinDateTime.Value.DateTime.ToDefaultTimeZone();
                            var leave = result2.AttendanceRecords[i].AttendanceIntervals.ElementAt(j).LeaveDateTime.Value.DateTime.ToDefaultTimeZone();
                            var duration = leave.Subtract(join);

                            participants.Add(new User()
                            {
                                End = leave,
                                Start = join,
                                Duration = duration,
                                Email = result2.AttendanceRecords[i].EmailAddress,
                                Name = result2.AttendanceRecords[i].Identity.DisplayName
                            });
                        }
                    }

                    report.Participants = participants.OrderBy(x => x.Start).ToList();
                }

                return report;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
