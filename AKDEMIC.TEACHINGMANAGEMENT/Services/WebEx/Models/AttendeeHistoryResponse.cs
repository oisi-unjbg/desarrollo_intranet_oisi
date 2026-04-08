using System.Xml.Serialization;

namespace AKDEMIC.TEACHINGMANAGEMENT.Services.WebEx.Models
{
    [XmlRoot(ElementName = "meetingAttendeeHistory", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
    public class MeetingAttendeeHistory
    {
        [XmlElement(ElementName = "meetingKey", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string MeetingKey { get; set; }
        [XmlElement(ElementName = "confName", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string ConfName { get; set; }
        [XmlElement(ElementName = "ipAddress", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string IpAddress { get; set; }
        [XmlElement(ElementName = "clientAgent", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string ClientAgent { get; set; }
        [XmlElement(ElementName = "name", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string Name { get; set; }
        [XmlElement(ElementName = "email", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string Email { get; set; }
        [XmlElement(ElementName = "joinTime", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string JoinTime { get; set; }
        [XmlElement(ElementName = "leaveTime", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string LeaveTime { get; set; }
        [XmlElement(ElementName = "duration", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string Duration { get; set; }
        [XmlElement(ElementName = "participantType", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string ParticipantType { get; set; }
        [XmlElement(ElementName = "voipDuration", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string VoipDuration { get; set; }
        [XmlElement(ElementName = "confID", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string ConfID { get; set; }
        [XmlElement(ElementName = "externalParticipant", Namespace = "http://www.webex.com/schemas/2002/06/service/history")]
        public string ExternalParticipant { get; set; }
        [XmlAttribute(AttributeName = "history", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string History { get; set; }
    }
}
