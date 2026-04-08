using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.EnrolledStudent
{
    public class ReportByOriginPdfViewModel
    {
        public string Department { get; set; }
        public string Province { get; set; }
        public string District { get; set; }
        public string Career { get; set; }
        public string Term { get; set; }
        public string JsPath { get; set; }

        public string Logo { get; set; }
        public string SuperiorText { get; set; }
        public string HeaderText { get; set; }
        public string SubheaderText { get; set; }

        public List<ReportByOriginPdFDetailViewModel> Students { get; set; }
        public IOrderedEnumerable<ReportOriginDatatableViewModel> Model { get; set; }
    }
    public class ReportByOriginPdFDetailViewModel
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Department { get; set; }
        public string Province { get; set; }
        public string District { get; set; }
    }
}
