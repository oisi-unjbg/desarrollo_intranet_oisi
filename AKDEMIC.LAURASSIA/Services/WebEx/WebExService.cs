// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.LAURASSIA.Services.WebEx.Models;
using Microsoft.Extensions.Options;

namespace AKDEMIC.LAURASSIA.Services.WebEx
{
    public class WebExService : IWebExService
    {
        private readonly WebExCredential _WebExCredential;

        public WebExService(IOptions<WebExCredentials> webexCredentials)
        {
            if (Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.HasWebex())
            {
                _WebExCredential = webexCredentials.Value.Configs.FirstOrDefault(x => x.Institution == CORE.Helpers.GeneralHelpers.GetTheme());
            }
        }

        #region Constants

        private string URL() => $"https://{_WebExCredential.SiteName}.webex.com/WBXService/XMLService";

        private readonly string LOGIN = "use:userLoginURL";
        private readonly string MEETINGKEY = "meet:meetingkey";
        private readonly string MEETINGURL = "meet:meetingLink";
        private readonly string MEETINGPASSWORD = "auo:sessionPassword";
        private readonly string ATTENDEEMEETINGURL = "meet:joinMeetingURL";
        private readonly string MEETINGUSAGE = "history:meetingUsageHistory";
        private readonly string MEETINGATTENDEEHISTORY = "history:meetingAttendeeHistory";

        #endregion

        private async Task<XmlDocument> WebRequest(HttpMethod method, string xmlStructure)
        {
            var request = System.Net.WebRequest.Create(URL());
            request.Method = method.ToString();
            request.ContentType = "application/x-www-form-urlencoded";

            var byteArray = Encoding.UTF8.GetBytes(xmlStructure);
            request.ContentLength = byteArray.Length;

            using (var dataStream = request.GetRequestStream())
            {
                dataStream.Write(byteArray, 0, byteArray.Length);

                using (var response = (HttpWebResponse)await request.GetResponseAsync())
                {
                    if (response.StatusCode == HttpStatusCode.OK)
                    {
                        var xmlResponse = Utility.XmlManager.GetXmlDocument(response.GetResponseStream());
                        var isValidXml = Utility.XmlManager.IsValidXml(xmlResponse);
                        return !isValidXml ? null : xmlResponse;
                    }
                    return null;
                }
            }
        }

        #region Meeting

        public async Task<string> AddMeeting(WebExCredential config, AddMeetingModel model)
        {
            config.SiteName = _WebExCredential.SiteName;

            var xmlStucture = Utility.StructureBuilder.GetCreateMeetingXmlStructure(model, config);
            var response = await WebRequest(HttpMethod.Post, xmlStucture);
            if (response == null) return null;
            return Utility.XmlManager.GetTagNameContent(response, MEETINGKEY);
        }

        public async Task DeleteMeeting(WebExCredential config, string id)
        {
            config.SiteName = _WebExCredential.SiteName;

            var xmlStucture = Utility.StructureBuilder.GetDeleteMeetingXmlStructure(id, config);
            await WebRequest(HttpMethod.Post, xmlStucture);
        }

        public async Task<string> GetHostUrlMeeting(WebExCredential config, string id)
        {
            config.SiteName = _WebExCredential.SiteName;

            var xmlStucture = Utility.StructureBuilder.GetMeetingXmlStructure(id, config);
            var response = await WebRequest(HttpMethod.Post, xmlStucture);
            if (response == null) return null;
            return Utility.XmlManager.GetTagNameContent(response, MEETINGURL);
        }

        public async Task<string> GetLoginUrlUser(WebExCredential config)
        {
            config.SiteName = _WebExCredential.SiteName;

            var xmlStucture = Utility.StructureBuilder.GetLoginUrlUserXmlStructure(config);
            var response = await WebRequest(HttpMethod.Post, xmlStucture);
            if (response == null) return null;
            return Utility.XmlManager.GetTagNameContent(response, LOGIN);
        }

        public async Task<string> GetJoinUrlMeeting(WebExCredential config, string id, string name, string email, string password)
        {
            config.SiteName = _WebExCredential.SiteName;

            var xmlStucture = Utility.StructureBuilder.GetJoinUrlMeetingXmlStructure(id, name, email, password, config);
            var response = await WebRequest(HttpMethod.Post, xmlStucture);
            if (response == null) return null;
            return Utility.XmlManager.GetTagNameContent(response, ATTENDEEMEETINGURL);
        }

        public async Task<string> GetTeleconferenceSession(WebExCredential config, string id)
        {
            config.SiteName = _WebExCredential.SiteName;

            var xmlStucture = Utility.StructureBuilder.GetTeleconferenceSession(id, config);
            var response = await WebRequest(HttpMethod.Post, xmlStucture);
            if (response == null) return null;
            return Utility.XmlManager.GetTagNameContent(response, MEETINGPASSWORD);
        }

        public async Task<List<RecordingsResult>> GetRecordings(WebExCredential config, string id)
        {
            config.SiteName = _WebExCredential.SiteName;

            var xmlStucture = Utility.StructureBuilder.GetListRecordings(id, config);
            var response = await WebRequest(HttpMethod.Post, xmlStucture);
            if (response == null) return null;

            var recordings = response.GetElementsByTagName("ep:recording");

            var list = new List<RecordingsResult>();

            for (var i = 0; i < recordings.Count; i++)
            {
                var xmlString = response.GetElementsByTagName("ep:recording")[i].OuterXml;
                var serializer = new XmlSerializer(typeof(Recording));
                Recording recording;

                using (var reader = new StringReader(xmlString))
                {
                    recording = (Recording)(serializer.Deserialize(reader));
                }

                list.Add(new RecordingsResult()
                {
                    playUrl = recording.StreamURL,
                    downloadUrl = recording.FileURL
                });
            }

            return list;
        }

        private async Task<MeetingUsageResponse> GetMeetingUsage(WebExCredential config, string id)
        {
            config.SiteName = _WebExCredential.SiteName;

            var xmlStucture = Utility.StructureBuilder.GetMeegingUsage(id, config);
            var response = await WebRequest(HttpMethod.Post, xmlStucture);
            if (response == null) return null;

            var xmlString = response.GetElementsByTagName(MEETINGUSAGE)[0].OuterXml;

            var serializer = new XmlSerializer(typeof(MeetingUsageResponse));
            MeetingUsageResponse usage;

            using (var reader = new StringReader(xmlString))
            {
                usage = (MeetingUsageResponse)(serializer.Deserialize(reader));
            }

            return usage;
        }

        public async Task<VirtualClassReport> GetAttendeeHistory(WebExCredential config, string id)
        {
            var meetingUsage = await GetMeetingUsage(config, id);

            config.SiteName = _WebExCredential.SiteName;

            var xmlStucture = Utility.StructureBuilder.GetAttendeeHistory(id, config);
            var response = await WebRequest(HttpMethod.Post, xmlStucture);
            if (response == null) return null;

            var listXML = response.GetElementsByTagName(MEETINGATTENDEEHISTORY);
            var serializer = new XmlSerializer(typeof(MeetingAttendeeHistory));

            var start = DateTime.ParseExact(meetingUsage.MeetingStartTime, "MM/dd/yyyy HH:mm:ss", null).ToDefaultTimeZone();
            var end = DateTime.ParseExact(meetingUsage.MeetingEndTime, "MM/dd/yyyy HH:mm:ss", null).ToDefaultTimeZone();

            var report = new VirtualClassReport()
            {
                Start = start,
                End = end,
                Duration = end.Subtract(start)
            };

            var list = new List<User>();

            for (var i = 0; i < listXML.Count; i++)
            {
                using (var reader = new StringReader(listXML[i].OuterXml))
                {
                    var data = (MeetingAttendeeHistory)(serializer.Deserialize(reader));

                    var join = DateTime.ParseExact(data.JoinTime, "MM/dd/yyyy HH:mm:ss", null).ToDefaultTimeZone();
                    var leave = DateTime.ParseExact(data.LeaveTime, "MM/dd/yyyy HH:mm:ss", null).ToDefaultTimeZone();

                    list.Add(new User
                    {
                        Name = data.Name,
                        Email = data.Email,
                        Start = DateTime.ParseExact(data.JoinTime, "MM/dd/yyyy HH:mm:ss", null).ToDefaultTimeZone(),
                        End = DateTime.ParseExact(data.LeaveTime, "MM/dd/yyyy HH:mm:ss", null).ToDefaultTimeZone(),
                        Duration = leave.Subtract(join)
                    });
                }
            }

            report.Participants = list.OrderByDescending(x => x.Name).ToList();
            return report;
        }

        #endregion
    }
}
