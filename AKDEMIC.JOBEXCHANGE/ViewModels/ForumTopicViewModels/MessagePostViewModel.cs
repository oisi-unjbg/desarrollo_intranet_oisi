using AKDEMIC.JOBEXCHANGE.Models;
using AKDEMIC.ENTITIES.Models.JobExchange;
using System;

namespace AKDEMIC.JOBEXCHANGE.ViewModels.ForumTopicViewModels
{
    public class MessagePostViewModel
    {
        public Guid Id { get; set; }
        public Guid? PostCitedId { get; set; }
        public string Message { get; set; }
        public string FullName { get; set; }
        public string DateCreation { get; set; }
        public string UserId { get; set; }
        public bool IsCurrent { get; set; }
        public ForumPost PostCited { get; set; }
        public PaginatedList<ForumPost> LstForumPost { get; set; }
    }
}
