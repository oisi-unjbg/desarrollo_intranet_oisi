using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.LaurassiaReportViewModels
{
    public class ActivityDetailViewModel
    {
        public string Deparment { get; set; }
        public string Course { get; set; }
        public string Section { get; set; }
        public string Name { get; set; }
        public string Activity { get; set; }
        public string Teacher { get; set; }
        public string DateBegin { get; set; }
        public DateTime Date { get; set; }
    }
}
