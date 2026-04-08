using System.Xml.Serialization;

namespace AKDEMIC.LAURASSIA.Services.WebEx.Models
{
    [XmlRoot(ElementName = "recording", Namespace = "http://www.webex.com/schemas/2002/06/service/ep")]
    public class Recording
    {
        //[XmlElement(ElementName = "recordingID", Namespace = "http://www.webex.com/schemas/2002/06/service/ep")]
        //public string RecordingID { get; set; }
        //[XmlElement(ElementName = "hostWebExID", Namespace = "http://www.webex.com/schemas/2002/06/service/ep")]
        //public string HostWebExID { get; set; }
        //[XmlElement(ElementName = "name", Namespace = "http://www.webex.com/schemas/2002/06/service/ep")]
        //public string Name { get; set; }
        //[XmlElement(ElementName = "createTime", Namespace = "http://www.webex.com/schemas/2002/06/service/ep")]
        //public string CreateTime { get; set; }
        //[XmlElement(ElementName = "timeZoneID", Namespace = "http://www.webex.com/schemas/2002/06/service/ep")]
        //public string TimeZoneID { get; set; }
        //[XmlElement(ElementName = "size", Namespace = "http://www.webex.com/schemas/2002/06/service/ep")]
        //public string Size { get; set; }
        [XmlElement(ElementName = "streamURL", Namespace = "http://www.webex.com/schemas/2002/06/service/ep")]
        public string StreamURL { get; set; }
        //[XmlElement(ElementName = "hostStreamURL", Namespace = "http://www.webex.com/schemas/2002/06/service/ep")]
        //public string HostStreamURL { get; set; }
        [XmlElement(ElementName = "fileURL", Namespace = "http://www.webex.com/schemas/2002/06/service/ep")]
        public string FileURL { get; set; }
        //[XmlElement(ElementName = "sessionKey", Namespace = "http://www.webex.com/schemas/2002/06/service/ep")]
        //public string SessionKey { get; set; }
        //[XmlElement(ElementName = "meetingUUID", Namespace = "http://www.webex.com/schemas/2002/06/service/ep")]
        //public string MeetingUUID { get; set; }
        //[XmlElement(ElementName = "trackingCode", Namespace = "http://www.webex.com/schemas/2002/06/service/ep")]
        //public string TrackingCode { get; set; }
        //[XmlElement(ElementName = "recordingType", Namespace = "http://www.webex.com/schemas/2002/06/service/ep")]
        //public string RecordingType { get; set; }
        //[XmlElement(ElementName = "duration", Namespace = "http://www.webex.com/schemas/2002/06/service/ep")]
        //public string Duration { get; set; }
        //[XmlElement(ElementName = "format", Namespace = "http://www.webex.com/schemas/2002/06/service/ep")]
        //public string Format { get; set; }
        //[XmlElement(ElementName = "serviceType", Namespace = "http://www.webex.com/schemas/2002/06/service/ep")]
        //public string ServiceType { get; set; }
        //[XmlElement(ElementName = "password", Namespace = "http://www.webex.com/schemas/2002/06/service/ep")]
        //public string Password { get; set; }
        //[XmlElement(ElementName = "passwordReq", Namespace = "http://www.webex.com/schemas/2002/06/service/ep")]
        //public string PasswordReq { get; set; }
        //[XmlElement(ElementName = "confID", Namespace = "http://www.webex.com/schemas/2002/06/service/ep")]
        //public string ConfID { get; set; }
        //[XmlElement(ElementName = "shareToMe", Namespace = "http://www.webex.com/schemas/2002/06/service/ep")]
        //public string ShareToMe { get; set; }
        //[XmlAttribute(AttributeName = "ep", Namespace = "http://www.w3.org/2000/xmlns/")]
        //public string Ep { get; set; }
    }
}
