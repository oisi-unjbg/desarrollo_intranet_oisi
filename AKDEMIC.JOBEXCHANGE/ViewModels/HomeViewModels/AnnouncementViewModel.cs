using System;
using System.Collections.Generic;

namespace AKDEMIC.JOBEXCHANGE.ViewModels.HomeViewModels
{
    public class AnnouncementViewModel
    {
        public Guid Id { get; set; }

        public string Message { get; set; }

        public string Title { get; set; }

        public bool AllRoles { get; set; }

        public bool AllCareers { get; set; }

        public IList<string> Careers { get; set; }

        public IList<string> Roles { get; set; }

        public DateTime DisplayTime { get; set; }

        public bool HasFile { get; set; }
    }
}
