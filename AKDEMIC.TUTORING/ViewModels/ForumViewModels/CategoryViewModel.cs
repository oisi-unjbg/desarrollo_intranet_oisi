using AKDEMIC.ENTITIES.Models.Intranet;
using System;
using System.Collections.Generic;

namespace AKDEMIC.TUTORING.ViewModels.ForumViewModels
{
    public class CategoryViewModel
    {
        public Guid GategoryID { get; set; }
        public List<Topic> Topics { get; set; }
    }
}
