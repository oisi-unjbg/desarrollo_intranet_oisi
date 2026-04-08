using System.Collections.Generic;

namespace AKDEMIC.ENROLLMENT.Areas.Admission.Models.PostulantViewModels
{
    public class ReportViewModel
    {
        public string Term { get; set; }

        public string Logo { get; set; }

        public List<PostulantViewModel> Postulants { get; set; }
    }
}
