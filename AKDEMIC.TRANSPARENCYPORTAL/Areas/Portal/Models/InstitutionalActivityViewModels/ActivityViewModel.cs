using System.Collections.Generic;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.InstitutionalActivityViewModels
{
    public class ActivityViewModel
    {
        public string Title { get; set; }

        public string Content { get; set; }

        public List<FileViewModel> Files { get; set; }
    }
}
