using System;
using System.Collections.Generic;

namespace AKDEMIC.ACADEMICEXCHANGE.ViewModels.ScholarshipViewModels
{
    public class ScholarshipViewModel
    {
        public Guid Id { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string Requirements { get; set; }
        public string UrlBanner { get; set; }
        public string Name { get; set; }
        public string Term { get; set; }
        public string Target { get; set; }
        public string Programs { get; set; }
        public List<ScholarshipFileViewModel> Files { get; set; }
    }
}
