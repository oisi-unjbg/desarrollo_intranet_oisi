using System;
using System.Collections.Generic;

namespace AKDEMIC.ENROLLMENT.Utility.Result
{
    public class GetChatsResult
    {
        public string status { get; set; }
        public string message { get; set; }
        public List<ChatResult> result { get; set; }
    }

    public class ChatResult
    {
        public Guid id { get; set; }
        public int messages { get; set; }
        public string userId { get; set; }
        public DateTime dateTime { get; set; }
    }
}
