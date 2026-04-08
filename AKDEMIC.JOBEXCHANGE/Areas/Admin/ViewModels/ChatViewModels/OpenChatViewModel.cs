using System;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.ChatViewModels
{
    public class OpenChatViewModel
    {
        public Guid Id { get; set; }
        public string User { get; set; }
        public LastMessageViewModel LMessage { get; set; }
    }
}
