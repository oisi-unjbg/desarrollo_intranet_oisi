using System;

namespace AKDEMIC.JOBEXCHANGE.ViewModels.ForumTopicViewModels
{
    public class ForumTopicViewModel
    {
        public Guid Id { get; set; }
        public Guid ForumPostId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public byte Category { get; set; }
        public string CategoryName { get; set; }
        public bool IsFavorite { get; set; } 
        public string UserName { get; set; }
        public string CreationDate { get; set; }
        public int TypeFile { get; set; }
        public int CountPosts { get; set; }
    }
}
