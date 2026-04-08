// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.TEACHINGMANAGEMENT.Services.Zoom.Models;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RestSharp;

namespace AKDEMIC.TEACHINGMANAGEMENT.Services.Zoom
{
    public class ZoomService : IZoomService
    {
        private readonly ZoomCredential zoomCredential;

        public ZoomService(IOptions<ZoomCredentials> zoomCredentials)
        {
            if (Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.HasZoom())
            {
                this.zoomCredential = zoomCredentials.Value.Configs.FirstOrDefault(x => x.Institution == CORE.Helpers.GeneralHelpers.GetTheme());
            }
        }

        #region Constants 

        private readonly string URL = "https://api.zoom.us/v2";
        private string URL_GET_TOKEN(string accountId) => $"https://zoom.us/oauth/token?grant_type=account_credentials&account_id={accountId}";
        private string URL_MEETING_PARTICIPANTS_GET(string uuid) => $"{URL}/report/meetings/{uuid}/participants?page_size=300";
        private string URL_GET_MEETINGS(string userId, string from, string to) => $"{URL}/report/users/{userId}/meetings?page_size=300&from={from}&to={to}";

        #endregion Constants
        private static string Base64Encode(string text)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(text);
            return Convert.ToBase64String(plainTextBytes);
        }

        private async Task<string> GetToken()
        {
            try
            {
                var webRequest = System.Net.WebRequest.Create(URL_GET_TOKEN(zoomCredential.AccountId));
                webRequest.Method = Method.Post.ToString();
                webRequest.ContentType = "application/json";
                webRequest.Headers.Add(HttpRequestHeader.Authorization, $"Basic {Base64Encode($"{zoomCredential.ClientId}:{zoomCredential.ClientSecret}")}");

                var response = (HttpWebResponse)(await webRequest.GetResponseAsync());
                var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
                return JsonConvert.DeserializeObject<GetTokenResponse>(responseString).access_token;
            }
            catch (Exception)
            {
                return null;
            }
        }
        public async Task<string> WebRequest(HttpMethod method, string url, string parameters = null)
        {
            try
            {
                var webRequest = System.Net.WebRequest.Create(url);
                webRequest.Method = method.ToString();
                webRequest.ContentType = "application/json";
                webRequest.Headers.Add(HttpRequestHeader.Authorization, $"Bearer {await GetToken()}");

                if (!string.IsNullOrEmpty(parameters))
                {
                    using (var stream = new StreamWriter(webRequest.GetRequestStream()))
                    {
                        stream.Write(parameters);
                    }
                }

                var response = (HttpWebResponse)(await webRequest.GetResponseAsync());
                var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
                return responseString;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<VirtualClassReport> GetReport(string meetingId, string userId, DateTime datetime)
        {
            var from = datetime.ToString("yyyy-MM-dd");

            var to = datetime.AddDays(1).ToString("yyyy-MM-dd");

            var jsonString = await WebRequest(HttpMethod.Get, URL_GET_MEETINGS(userId, from, to));

            if (jsonString == null) return null;

            var result = JsonConvert.DeserializeObject<GetMeetingsResponse>(jsonString);

            var report = new VirtualClassReport();

            var participants = new List<User>();

            var virtualClasses = result.meetings.Where(x => x.id == meetingId).OrderBy(x => x.start_time).ToList();

            if (virtualClasses.Count == 0) return null;

            report.Start = virtualClasses.First().start_time.ToDefaultTimeZone();

            report.End = virtualClasses.Last().end_time.ToDefaultTimeZone();

            for (var i = 0; i < virtualClasses.Count; i++)
            {
                var uuid = virtualClasses[i].uuid;

                var encode1 = HttpUtility.UrlEncode(uuid);
                var encode2 = HttpUtility.UrlEncode(encode1);

                var jsonString2 = await WebRequest(HttpMethod.Get, URL_MEETING_PARTICIPANTS_GET(encode2));

                if (jsonString2 == null) return null;

                var result2 = JsonConvert.DeserializeObject<GetMeetingParticipantsResponse>(jsonString2);

                for (var j = 0; j < result2.participants.Count; j++)
                {
                    var participant = result2.participants[j];

                    var duration = participant.leave_time.Subtract(participant.join_time);

                    var participantReport = new User()
                    {
                        Name = participant.name,
                        Email = participant.user_email,
                        Start = participant.join_time.ToDefaultTimeZone(),
                        End = participant.leave_time.ToDefaultTimeZone(),
                        Duration = duration
                    };

                    participants.Add(participantReport);
                }
            }

            participants = participants.OrderBy(x => x.Start).ToList();

            report.Participants = participants;

            return report;
        }
    }
}
