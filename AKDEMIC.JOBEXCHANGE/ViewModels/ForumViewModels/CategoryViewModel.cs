using AKDEMIC.ENTITIES.Models.Intranet;
using System;
using System.Collections.Generic;

namespace AKDEMIC.JOBEXCHANGE.ViewModels.ForumViewModels
{
    public class CategoryViewModel
    {
        public Guid ForumId { get; set; }
        public Guid TopicId { get; set; }
        public int PostCount { get; set; }
        public string CreatedAt { get; set; }
        public string FullName { get; set; }
        public string Title { get; set; }
    }
}
