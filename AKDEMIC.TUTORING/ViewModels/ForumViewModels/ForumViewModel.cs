using AKDEMIC.ENTITIES.Models.Intranet;
using System.Collections.Generic;

namespace AKDEMIC.TUTORING.ViewModels.ForumViewModels
{

    public class ForumViewModel
    {
        public List<Forum> Forums { get; set; }

        public ForumViewModel()
        {
            Forums = new List<Forum>();
        }
    }
}
