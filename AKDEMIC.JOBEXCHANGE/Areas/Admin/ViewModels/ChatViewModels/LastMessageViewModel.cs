using System;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.ChatViewModels
{
    public class LastMessageViewModel
    {
        public DateTime Date { get; set; }
        public Guid MessageId { get; set; }
        public string Text { get; set; }
    }
}
