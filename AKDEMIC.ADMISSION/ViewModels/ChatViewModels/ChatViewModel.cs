using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.ViewModels.ChatViewModels
{
    public class ConnectedUsersViewModels
    {
        public string Id { get; set; }
        public string Dni { get; set; }
        public string Username { get; set; }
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
        public IFormFile File { get; set; }
        public bool IsImage { get; set; }
        public string FileName { get; set; }
    }
    public class ObtainMessagesViewModel
    {
        public string message { get; set; }
        public bool isSend { get; set; }
        public bool isImage { get; set; }
        public string fileName { get; set; }
        public DateTime MessageDate { get; set; }
    }

    public class ObtainPersonalizedReponseViewModel
    {
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string Text { get; set; }
    }

}
