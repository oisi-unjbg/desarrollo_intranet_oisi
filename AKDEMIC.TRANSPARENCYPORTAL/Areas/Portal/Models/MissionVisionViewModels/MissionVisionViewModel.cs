using System;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.MissionVisionViewModels
{
    public class MissionVisionViewModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Url { get; set; }

        public string UrlFile { get; set; }
    }
}
