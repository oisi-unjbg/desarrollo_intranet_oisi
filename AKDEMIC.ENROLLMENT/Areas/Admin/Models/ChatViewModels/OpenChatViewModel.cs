using System;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.ChatViewModels
{
    public class OpenChatViewModel
    {
        public Guid Id { get; set; }
        public string User { get; set; }
        public LastMessageViewModel LMessage { get; set; }
    }
}
