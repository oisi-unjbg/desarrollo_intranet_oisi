using AKDEMIC.ENTITIES.Models.Intranet;
using System;
using System.Collections.Generic;

namespace AKDEMIC.JOBEXCHANGE.ViewModels.ForumViewModels
{
    public class ForumViewModel
    {
        //public List<Forum> Forums { get; set; }
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}
