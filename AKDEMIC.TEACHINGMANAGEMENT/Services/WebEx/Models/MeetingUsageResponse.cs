using System.Xml.Serialization;

namespace AKDEMIC.TEACHINGMANAGEMENT.Services.WebEx.Models
{
    [XmlRoot(ElementName = "meetingUsageHistory", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
    public class MeetingUsageResponse
    {
        [XmlElement(ElementName = "sessionKey", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string SessionKey { get; set; }
        [XmlElement(ElementName = "confName", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string ConfName { get; set; }
        [XmlElement(ElementName = "meetingStartTime", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string MeetingStartTime { get; set; }
        [XmlElement(ElementName = "meetingEndTime", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string MeetingEndTime { get; set; }
        [XmlElement(ElementName = "duration", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string Duration { get; set; }
        [XmlElement(ElementName = "timezone", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string Timezone { get; set; }
        [XmlElement(ElementName = "meetingType", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string MeetingType { get; set; }
        [XmlElement(ElementName = "hostWebexID", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string HostWebexID { get; set; }
        [XmlElement(ElementName = "hostName", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string HostName { get; set; }
        [XmlElement(ElementName = "hostEmail", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string HostEmail { get; set; }
        [XmlElement(ElementName = "totalCallInMinutes", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string TotalCallInMinutes { get; set; }
        [XmlElement(ElementName = "totalPeopleMinutes", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string TotalPeopleMinutes { get; set; }
        [XmlElement(ElementName = "totalCallInTollfreeMinutes", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string TotalCallInTollfreeMinutes { get; set; }
        [XmlElement(ElementName = "totalCallOutDomestic", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string TotalCallOutDomestic { get; set; }
        [XmlElement(ElementName = "totalCallOutInternational", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string TotalCallOutInternational { get; set; }
        [XmlElement(ElementName = "totalVoipMinutes", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string TotalVoipMinutes { get; set; }
        [XmlElement(ElementName = "userID", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string UserID { get; set; }
        [XmlElement(ElementName = "totalParticipants", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string TotalParticipants { get; set; }
        [XmlElement(ElementName = "totalParticipantsVoip", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string TotalParticipantsVoip { get; set; }
        [XmlElement(ElementName = "totalParticipantsCallIn", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string TotalParticipantsCallIn { get; set; }
        [XmlElement(ElementName = "totalParticipantsCallOut", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string TotalParticipantsCallOut { get; set; }
        [XmlElement(ElementName = "confID", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string ConfID { get; set; }
        [XmlElement(ElementName = "peakAttendee", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string PeakAttendee { get; set; }
    }
}
