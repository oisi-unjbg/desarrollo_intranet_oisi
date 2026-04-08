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
using AKDEMIC.LAURASSIA.Services.Zoom.Models;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RestSharp;

namespace AKDEMIC.LAURASSIA.Services.Zoom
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
        private string URL_USER_GET(string email) => $"{URL}/users/{email}";
        private string URL_MEETING_ADD(string userId) => $"{URL}/users/{userId}/meetings";
        private string URL_MEETING_DELETE(string meetingId) => $"{URL}/meetings/{meetingId}";
        private string URL_MEETING_FINISH(string meetingId) => $"{URL}/meetings/{meetingId}/status";
        private string URL_MEETING_REGISTRANT_ADD(string meetingId) => $"{URL}/meetings/{meetingId}/registrants";
        private string URL_MEETING_PARTICIPANTS_GET(string uuid) => $"{URL}/report/meetings/{uuid}/participants?page_size=300";
        private string URL_LIST_ALL_RECORDINGS(string userId, string from, string to) => $"{URL}/users/{userId}/recordings?from={from}&to={to}&page_size=300";
        private string URL_GET_MEETING(string meetingId) => $"{URL}/meetings/{meetingId}";
        private string URL_GET_MEETINGS(string userId, string from, string to) => $"{URL}/report/users/{userId}/meetings?page_size=300&from={from}&to={to}";

        #endregion Constants

        #region Methods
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

        private async Task<string> WebRequest(HttpMethod method, string url, string parameters = null)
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

        public async Task<AddMeetingResponse> AddMeeting(AddMeetingModel model)
        {
            var random = new Random();

            var data = new AddMeetingRequest()
            {
                type = 2,
                topic = model.Name,
                password = random.Next(1000000000, 1999999999).ToString(),
                timezone = "America/Lima",
                duration = model.Duration,
                agenda = model.Description,
                start_time = model.StartTime,
                settings = new SettingsRequest()
                {
                    approval_type = 0,
                    host_video = true,
                    enforce_login = true,
                    registration_type = 1,
                    participant_video = true,
                    auto_recording = "cloud",
                    meeting_authentication = false,
                    registrants_email_notification = false,
                    global_dial_in_countries = new List<string>() { "PE" }
                }
            };

            var parameters = JsonConvert.SerializeObject(data);

            var jsonString = await WebRequest(HttpMethod.Post, URL_MEETING_ADD(model.UserId), parameters);

            if (jsonString == null) return null;

            return JsonConvert.DeserializeObject<AddMeetingResponse>(jsonString);
        }

        public async Task<GetMeetingResponse> GetMeeting(string meetingId)
        {
            var jsonString = await WebRequest(HttpMethod.Get, URL_GET_MEETING(meetingId));

            if (jsonString == null) return new GetMeetingResponse() { message = "No se encontró la videoconferencia." };

            return JsonConvert.DeserializeObject<GetMeetingResponse>(jsonString);
        }

        public async Task FinishMeeting(string meetingId)
        {
            var data = new FinishMeetingRequest() { action = "end" };

            var parameters = JsonConvert.SerializeObject(data);

            await WebRequest(HttpMethod.Put, URL_MEETING_FINISH(meetingId), parameters);
        }

        public async Task DeleteMeeting(string meetingId)
        {
            await WebRequest(HttpMethod.Delete, URL_MEETING_DELETE(meetingId));
        }

        public async Task<List<RecordingsResult>> GetMeetingRecordings(string meetingId, string userId, DateTime datetime)
        {
            datetime = datetime.ToDefaultTimeZone();

            var from = datetime.ToString("yyyy-MM-dd");

            var to = datetime.AddDays(1).ToString("yyyy-MM-dd");

            var jsonString = await WebRequest(HttpMethod.Get, URL_LIST_ALL_RECORDINGS(userId, from, to));

            if (jsonString == null) return null;

            var result = JsonConvert.DeserializeObject<GetMeetingRecordingsResponse>(jsonString);

            var recordings = result.meetings.Where(x => x.id == meetingId).ToList();

            var list = new List<RecordingsResult>();

            for (var i = 0; i < recordings.Count; i++)
            {
                if (recordings[i].recording_files != null)
                {
                    for (var j = 0; j < recordings[i].recording_files.Count; j++)
                    {
                        if (recordings[i].recording_files[j].file_type == "MP4")
                        {
                            var playUrl = recordings[i].recording_files[j].play_url;
                            var downloadUrl = recordings[i].recording_files[j].download_url;
                            var start = recordings[i].recording_files[j].recording_start.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm");
                            var end = recordings[i].recording_files[j].recording_end == null ? "-" : recordings[i].recording_files[j].recording_end.Value.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm");

                            list.Add(new RecordingsResult()
                            {
                                end = end,
                                start = start,
                                playUrl = playUrl,
                                downloadUrl = downloadUrl
                            });
                        }
                    }
                }
            }

            list = list.OrderBy(x => x.start).ToList();

            return list;
        }

        public async Task<AddMeetingRegistrantResponse> AddMeetingRegistrant(AddMeetingRegistrantRequest model, string meetingId)
        {
            var parameters = JsonConvert.SerializeObject(model);

            var jsonString = await WebRequest(HttpMethod.Post, URL_MEETING_REGISTRANT_ADD(meetingId), parameters);

            if (jsonString == null) return null;

            return JsonConvert.DeserializeObject<AddMeetingRegistrantResponse>(jsonString);
        }

        public async Task<string> GetUserId(string email)
        {
            var jsonString = await WebRequest(HttpMethod.Get, URL_USER_GET(email));

            if (jsonString == null) return null;

            var user = JsonConvert.DeserializeObject<GetUserResponse>(jsonString);

            return user.id;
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

        #endregion Methods
    }
}
