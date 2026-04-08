using System;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.ChatViewModels
{
    public class ConnectedUsersViewModels
    {
        public string Id { get; set; }
        public string User { get; set; }
        public int Count { get; set; }
        public bool IsConnected { get; set; }
        public string userImg { get; set; }
    }
    public class ChatViewModel
    {
        public object ConnectedUsers { get; set; }
        public string ActualUserId { get; set; }
    }
    public class SendingMessage
    {
        public string RecivingId { get; set; }
        public string message { get; set; }
    }
    public class ObtainMessagesViewModel
    {
        public string message { get; set; }
        public bool isSend { get; set; }
        public DateTime MessageDate { get; set; }
    }
}
