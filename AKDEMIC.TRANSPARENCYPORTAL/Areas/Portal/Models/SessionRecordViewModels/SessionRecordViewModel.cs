using System;
using System.Collections.Generic;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.SessionRecordViewModels
{
    public class SessionRecordViewModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; }

        public string Content { get; set; }
        public bool FacultyEnabled { get; set; }
        public List<FileViewModel> Files { get; set; }
    }
}
