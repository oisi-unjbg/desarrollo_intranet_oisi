using System;

namespace AKDEMIC.ENROLLMENT.Utility.Request
{
    public class AddChatRequest
    {
        public string TransmitterId { get; set; }
        public string ReceiverId { get; set; }
        public Guid? SectionId { get; set; }
    }
}
