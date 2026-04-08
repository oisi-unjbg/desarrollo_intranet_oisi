// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using AKDEMIC.LAURASSIA.Services.WebEx.Models;

namespace AKDEMIC.LAURASSIA.Services.WebEx.Utility
{
    public class StructureBuilder
    {
        private const string CREATEMETTINGTYPEROUTE = "java:com.webex.service.binding.meeting.CreateMeeting";
        private const string DELETEMEETINGTYPEROUTE = "java:com.webex.service.binding.meeting.DelMeeting";
        private const string GETLOGINURLUSER = "java:com.webex.service.binding.user.GetloginurlUser";
        private const string GETJOINURLMEETING = "java:com.webex.service.binding.meeting.GetjoinurlMeeting";
        private const string GETHOSTURLMEETING = "java:com.webex.service.binding.meeting.GethosturlMeeting";
        private const string GETMEETING = "java:com.webex.service.binding.meeting.GetMeeting";
        private const string GETRECORDINGS = "java:com.webex.service.binding.ep.LstRecording";
        private const string GETTELECONFERENCESESSION = "java:com.webex.service.binding.meeting.auo.GetTeleconferenceSession";
        private const string GETATTENDEEHISTORY = "java:com.webex.service.binding.history.LstmeetingattendeeHistory";
        private const string GETMEETINGUSAGE = "java:com.webex.service.binding.history.LstmeetingusageHistory";
        private const string GETUSERS = "java:com.webex.service.binding.user.LstsummaryUser";

        private static string FormatStructure(WebExCredential config, string toConcat, string typeRoute)
        {
            string strXML = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\r\n";
            strXML += "<serv:message xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:serv=\"http://www.webex.com/schemas/2002/06/service\" xsi:schemaLocation=\"http://www.webex.com/schemas/2002/06/service http://www.webex.com/schemas/2002/06/service/service.xsd\">\r\n";
            strXML += "<header>\r\n";
            strXML += "<securityContext>\r\n";
            strXML += $"<webExID>{config.WebExId}</webExID>\r\n";
            strXML += $"<password>{config.Password.Replace("&", "&amp;")}</password>\r\n";
            strXML += $"<siteName>{config.SiteName}</siteName>\r\n";
            strXML += "</securityContext>\r\n";
            strXML += "</header>\r\n";
            strXML += "<body>\r\n";
            strXML += $"<bodyContent xsi:type=\"{typeRoute}\">\r\n";
            strXML += toConcat;
            strXML += "</bodyContent>\r\n";
            strXML += "</body>\r\n";
            strXML += "</serv:message>\r\n";

            return strXML;
        }

        public static string GetCreateMeetingXmlStructure(AddMeetingModel model, WebExCredential config)
        {
            var xml = "";
            xml += $"<accessControl>";
            //xml += $"<meetingPassword>{model.Password}</meetingPassword>";
            xml += $"<enforcePassword>false</enforcePassword>";
            xml += $"</accessControl>";

            xml += $"<metaData>";
            xml += $"<meetingType>3</meetingType>";
            xml += $"<confName>{model.Name}</confName>";
            xml += $"<greeting>{model.Greeting}</greeting>";
            xml += $"</metaData>";

            xml += $"<participants>";
            xml += $"<maxUserNumber>{model.MaxNumberUsers}</maxUserNumber>";
            xml += $"<attendees>";

            foreach (var attendee in model.Attendees)
            {
                xml += $"<attendee>";
                xml += $"<person>";
                xml += $"<name>{attendee.Name}</name>";
                xml += $"<email>{attendee.Email}</email>";
                xml += $"</person>";
                xml += $"</attendee>";
            }

            xml += $"</attendees>";
            xml += $"</participants>";

            xml += $"<enableOptions>";
            xml += $"<chat>true</chat>";
            xml += $"<audioVideo>true</audioVideo>";
            xml += $"<supportE2E>true</supportE2E>";
            xml += $"<autoRecord>true</autoRecord>";
            xml += $"</enableOptions>";

            xml += $"<schedule>";
            xml += $"<startDate>{model.StartDate}</startDate>";
            xml += $"<joinTeleconfBeforeHost>false</joinTeleconfBeforeHost>";

            xml += $"<duration>{model.Duration}</duration>";
            xml += $"<timeZoneID>{model.TimeZoneID}</timeZoneID>";
            xml += $"</schedule>";

            var result = FormatStructure(config, xml, CREATEMETTINGTYPEROUTE);
            return result;
        }

        public static string GetDeleteMeetingXmlStructure(string id, WebExCredential config)
        {
            var xml = $"<meetingKey>{id}</meetingKey>";
            var result = FormatStructure(config, xml, DELETEMEETINGTYPEROUTE);
            return result;
        }

        public static string GetHostUrlMeetingXmlStructure(string id, WebExCredential config)
        {
            var xml = $"<sessionKey>{id}</sessionKey>";
            var result = FormatStructure(config, xml, GETHOSTURLMEETING);
            return result;
        }

        public static string GetMeetingXmlStructure(string id, WebExCredential config)
        {
            var xml = $"<meetingKey>{id}</meetingKey>";
            var result = FormatStructure(config, xml, GETMEETING);
            return result;
        }

        public static string GetLoginUrlUserXmlStructure(WebExCredential config)
        {
            var xml = $"<webExID>{config.WebExId}</webExID>";
            var result = FormatStructure(config, xml, GETLOGINURLUSER);
            return result;
        }

        public static string GetJoinUrlMeetingXmlStructure(string id, string name, string email, string password, WebExCredential config)
        {
            var xml = "";
            xml += $"<sessionKey>{id}</sessionKey>";
            xml += $"<attendeeName>{name}</attendeeName>";
            xml += $"<attendeeEmail>{email}</attendeeEmail>";
            xml += $"<meetingPW>{password}</meetingPW>";

            var result = FormatStructure(config, xml, GETJOINURLMEETING);
            return result;
        }

        public static string GetTeleconferenceSession(string id, WebExCredential config)
        {
            var xml = $"<sessionKey>{id}</sessionKey>";
            var result = FormatStructure(config, xml, GETTELECONFERENCESESSION);
            return result;
        }

        public static string GetListRecordings(string id, WebExCredential config)
        {
            var xml = "";
            xml += $"<sessionKey>{id}</sessionKey>";
            xml += $"<returnShareToMeRecording>false</returnShareToMeRecording>";
            var result = FormatStructure(config, xml, GETRECORDINGS);
            return result;
        }

        public static string GetMeegingUsage(string id, WebExCredential config)
        {
            var xml = "";
            xml += $"<meetingKey>{id}</meetingKey>              ";
            xml += $"<listControl>                              ";
            xml += $"    <serv:startFrom>1</serv:startFrom>     ";
            xml += $"    <serv:maximumNum>100</serv:maximumNum> ";
            xml += $"    <serv:listMethod>OR</serv:listMethod>  ";
            xml += $"</listControl>                             ";
            xml += $"<order>                                    ";
            xml += $"    <orderBy>CONFNAME</orderBy>            ";
            xml += $"    <orderAD>ASC</orderAD>                 ";
            xml += $"</order>                                   ";
            xml += $"<inclAudioOnly>TRUE</inclAudioOnly>        ";
            var result = FormatStructure(config, xml, GETMEETINGUSAGE);
            return result;
        }

        public static string GetAttendeeHistory(string id, WebExCredential config)
        {
            var xml = "";
            xml += $"<meetingKey>{id}</meetingKey>";
            xml += $"<listControl>                              ";
            xml += $"    <serv:startFrom>1</serv:startFrom>     ";
            xml += $"    <serv:maximumNum>100</serv:maximumNum> ";
            xml += $"    <serv:listMethod>OR</serv:listMethod>  ";
            xml += $"</listControl>                             ";
            xml += $"<order>                                    ";
            xml += $"    <orderBy>CONFID</orderBy>              ";
            xml += $"    <orderAD>ASC</orderAD>                 ";
            xml += $"</order>                                   ";
            xml += $"<inclAudioOnly>TRUE</inclAudioOnly>        ";

            var result = FormatStructure(config, xml, GETATTENDEEHISTORY);
            return result;
        }

        public static string GetUsers(WebExCredential config)
        {
            var xml = "";
            xml += "<listControl>                             ";
            xml += "    <serv:startFrom>1</serv:startFrom>    ";
            xml += "    <serv:maximumNum>100</serv:maximumNum>";
            xml += "    <serv:listMethod>AND</serv:listMethod>";
            xml += "</listControl>                            ";
            xml += "<order>                                   ";
            xml += "    <orderBy>UID</orderBy>                ";
            xml += "    <orderAD>ASC</orderAD>                ";
            xml += "</order>                                  ";

            var result = FormatStructure(config, xml, GETUSERS);
            return result;
        }
    }
}
