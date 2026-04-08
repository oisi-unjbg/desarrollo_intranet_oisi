using System.Collections.Generic;

namespace AKDEMIC.ADMISSION.Areas.Admission.ViewModels.PostulantViewModels
{
    public class ReportViewModel
    {
        public string Term { get; set; }

        public string Logo { get; set; }

        public List<PostulantViewModel> Postulants { get; set; }
    }
}
