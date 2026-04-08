using System.Collections.Generic;

namespace AKDEMIC.ADMISSION.Areas.Admission.ViewModels.ResultsViewModels
{
    public class ReportViewModel
    {
        public string Term { get; set; }

        public string AdmissionType { get; set; }

        public string Faculty { get; set; }

        public string Career { get; set; }

        public List<PostulantViewModel> Postulants { get; set; }

        public string LogoImgPath { get; set; }
    }
}
