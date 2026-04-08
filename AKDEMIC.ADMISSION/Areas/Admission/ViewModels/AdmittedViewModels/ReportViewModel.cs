using System.Collections.Generic;

namespace AKDEMIC.ADMISSION.Areas.Admission.ViewModels.AdmittedViewModels
{
    public class ReportViewModel
    {
        public string Term { get; set; }
        public string Faculty { get; set; }
        public string Career { get; set; }
        public int Pages { get; set; }
        public int RowForPage { get; set; }
        public string ImagePathLogo { get; set; }
        public List<AdmittedViewModel> AdmittedList { get; set; }
    }
    public class AdmittedViewModel
    {
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Modality { get; set; }
    }
}
