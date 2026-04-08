// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using AKDEMIC.TEACHINGMANAGEMENT.Services.WebEx.Models;

namespace AKDEMIC.TEACHINGMANAGEMENT.Services.WebEx.Utility
{
    public class StructureBuilder
    {
        private const string GETMEETING = "java:com.webex.service.binding.meeting.GetMeeting";
        private const string GETMEETINGUSAGE = "java:com.webex.service.binding.history.LstmeetingusageHistory";
        private const string GETATTENDEEHISTORY = "java:com.webex.service.binding.history.LstmeetingattendeeHistory";
        private const string GETTELECONFERENCESESSION = "java:com.webex.service.binding.meeting.auo.GetTeleconferenceSession";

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

        public static string GetMeetingXmlStructure(string id, WebExCredential config)
        {
            var xml = $"<meetingKey>{id}</meetingKey>";
            var result = FormatStructure(config, xml, GETMEETING);
            return result;
        }

        public static string GetTeleconferenceSession(string id, WebExCredential config)
        {
            var xml = $"<sessionKey>{id}</sessionKey>";
            var result = FormatStructure(config, xml, GETTELECONFERENCESESSION);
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
    }
}
