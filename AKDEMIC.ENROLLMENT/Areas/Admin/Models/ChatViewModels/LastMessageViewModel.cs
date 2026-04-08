using System;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.ChatViewModels
{
    public class LastMessageViewModel
    {
        public DateTime Date { get; set; }
        public Guid MessageId { get; set; }
        public string Text { get; set; }
    }
}
