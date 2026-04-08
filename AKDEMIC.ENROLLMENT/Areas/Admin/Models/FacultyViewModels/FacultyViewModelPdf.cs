using System.Collections.Generic;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.FacultyViewModels
{
    public class FacultyViewModelPdf
    {
        public string Logo { get; set; }
        public List<FacultyViewModel>  Faculties { get; set; }
    }
}
