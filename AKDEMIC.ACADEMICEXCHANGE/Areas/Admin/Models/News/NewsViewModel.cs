using System;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.News
{
    public class NewsViewModel
    {
        public Guid? Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Url { get; set; }
    }
}
