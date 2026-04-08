using System;

namespace AKDEMIC.ENROLLMENT.Utility.Request
{
    public class AddMessageRequest
    {
        public string UserId { get; set; }
        public string Text { get; set; }
        public Guid ChatId { get; set; }
        public DateTime DateTime { get; set; }
    }
}
