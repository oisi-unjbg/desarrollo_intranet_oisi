using AKDEMIC.ENTITIES.Models.JobExchange;
using System;

namespace AKDEMIC.JOBEXCHANGE.ViewModels.ForumTopicViewModels
{
    public class ForumPostViewModel
    {
        public Guid Id { get; set; }
        public string Message { get; set; }
        public Guid? PostCitedId { get; set; }
        public ForumPost PostCited { get; set; }
    }
}
