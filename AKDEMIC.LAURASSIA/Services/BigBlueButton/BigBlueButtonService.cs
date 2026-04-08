// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Net;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.LAURASSIA.Services.BigBlueButton.Models;
using AKDEMIC.LAURASSIA.Services.Utility;

namespace AKDEMIC.LAURASSIA.Services.BigBlueButton
{
    public class BigBlueButtonService : IBigBlueButtonService
    {
        private readonly string Url = "https://videoconferencias.unf.edu.pe/bigbluebutton/api/";
        private readonly string Salt = "23pDuun9FUIvOwV7I2Pn7aAqolOAqrpnbvdNCUskqTI";

        public MeetingCreateResponse Create(string meetingId, string name, string welcome, double duration, string logoutUrl, bool record = true, bool allowStartStopRecording = true, bool autoStartRecording = false, string meetingEndUrl = null, string recordingEndUrl = null)
        {
            var qb = new QueryStringBuilder
            {
                {"meetingID", meetingId},
                {"name", FormatName(name)},
                {"attendeePW", null},
                {"moderatorPW", null},
                {"record", record.ToString()},
                {"allowStartStopRecording", allowStartStopRecording.ToString()},
                {"autoStartRecording", autoStartRecording.ToString()},
                {"welcome", FormatName(welcome)},
                {"duration", duration.ToString()},
                {"endWhenNoModeratorDelayInMinutes", 15.ToString()},
                {"recordingmarks", "true"},
                {"logoutURL", logoutUrl},
                {"meta_endCallbackUrl", (meetingEndUrl)},
                {"meta_bbb-recording-ready-url",(recordingEndUrl)},
            };
            qb.Add("checksum", GenerateChecksum("create", qb.ToString()));
            return Response.Parse<MeetingCreateResponse>(HttpGet(Url + "create?" + qb));
        }

        public string Join(string meetingId, string name, string userId, string password, bool redirect = true)
        {
            var qb = new QueryStringBuilder
            {
                {"fullName", name},
                {"meetingID", meetingId},
                {"userID", userId},
                {"password", password},
                {"redirect", redirect.ToString().ToLower()}
            };
            qb.Add("checksum", GenerateChecksum("join", qb.ToString()));
            return Url + "join?" + qb;
        }

        public Response End(string meetingId, string password)
        {
            var qb = new QueryStringBuilder
            {
                {"meetingID", meetingId},
                {"password", password},
            };
            qb.Add("checksum", GenerateChecksum("end", qb.ToString()));
            return Response.Parse<Response>(HttpGet(Url + "end?" + qb));
        }

        //public IsMeetingRunningResponse IsMeetingRunning(string meetingId)
        //{
        //    var qb = new QueryStringBuilder
        //    {
        //        {"meetingID", meetingId}
        //    };
        //    qb.Add("checksum", GenerateChecksum("isMeetingRunning", qb.ToString()));
        //    return Response.Parse<IsMeetingRunningResponse>(HttpGet(Url + "isMeetingRunning?" + qb));
        //}

        //public MeetingInfoResponse GetMeetingInfo(string meetingId, string password)
        //{
        //    var qb = new QueryStringBuilder
        //    {
        //        {"meetingID", meetingId},
        //        //{"password", password},
        //    };
        //    qb.Add("checksum", GenerateChecksum("getMeetingInfo", qb.ToString()));
        //    return Response.Parse<MeetingInfoResponse>(HttpGet(Url + "getMeetingInfo?" + qb));
        //}

        //public GetMeetingResponse GetMeetings()
        //{
        //    var qb = new QueryStringBuilder();
        //    qb.Add("checksum", GenerateChecksum("getMeetings", qb.ToString()));
        //    return Response.Parse<GetMeetingResponse>(HttpGet(Url + "getMeetings?" + qb));
        //}

        public List<RecordingsResult> GetRecordings(string meetingId = null, string recordId = null)
        {
            var qb = new QueryStringBuilder();
            if (!string.IsNullOrWhiteSpace(meetingId)) qb.Add("meetingID", meetingId);
            if (!string.IsNullOrWhiteSpace(meetingId) && !string.IsNullOrWhiteSpace(recordId)) qb.Add("recordID", recordId);
            qb.Add("checksum", GenerateChecksum("getRecordings", qb.ToString()));
            var response = Response.Parse<GetRecordingsResponse>(HttpGet(Url + "getRecordings?" + qb));

            var list = new List<RecordingsResult>();

            for (var i = 0; i < response.Recordings.Count; i++)
            {
                var recording = response.Recordings[i];

                for (var j = 0; j < recording.Playbacks.Count; j++)
                {
                    list.Add(new RecordingsResult()
                    {
                        playUrl = recording.Playbacks[j].Url,
                        downloadUrl = recording.Playbacks[j].Url
                    });
                }
            }

            return list;
        }

        private string FormatName(string name)
        {
            name = name.Replace("´", "");
            name = name.Replace("'", "");
            name = name.Replace("°", "");
            name = name.Replace("º", "");
            name = name.RemoveDiacritics();
            return name;
        }

        private static string HttpGet(string url)
        {
            using (var wb = new WebClient())
            {
                Console.WriteLine(url);
                return wb.DownloadString(url);
            }
        }

        private string GenerateChecksum(string apicallName, string parameters)
        {
            return SHA1.SHA1HashStringForUTF8String(apicallName + parameters + Salt);
        }
    }
}
